using System.Diagnostics;
using System.Net;
using System.Net.Mail;
using Api.Adapters.Kafka;
using Api.Settings;
using Confluent.Kafka;
using Core.Application.UseCases.SendConfirmationEmail;
using Core.Domain.Services;
using Core.Ports.Smtp;
using Infrastructure.Adapters.Postgres;
using Infrastructure.Adapters.Postgres.Inbox;
using Infrastructure.Adapters.Smtp;
using Infrastructure.Settings;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using NotificationKafkaEvents;
using Npgsql;
using Quartz;
using Serilog;
using Serilog.Events;
using Serilog.Sinks.SystemConsole.Themes;

namespace Api;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection RegisterPostgresDataContext(this IServiceCollection services, 
        IConfiguration configuration)
    {
        var dbSettings = configuration.GetSection("DbConnectionSettings").Get<DbConnectionSettings>();
        var dataSourceBuilder = new NpgsqlDataSourceBuilder
        {
            ConnectionStringBuilder =
            {
                ApplicationName = "Notification",
                Host = dbSettings!.Host,
                Port = dbSettings.Port,
                Database = dbSettings.Database,
                Username = dbSettings.Username,
                Password = dbSettings.Password
            }
        };
        var dataSource = dataSourceBuilder.Build(); 
        
        services.AddDbContext<DataContext>(optionsBuilder =>
        {
            optionsBuilder.UseNpgsql(dataSource,
                npgsqlOptions => npgsqlOptions.MigrationsAssembly(typeof(DataContext).Assembly));
            optionsBuilder.EnableSensitiveDataLogging();
        });
        
        return services;
    }

    public static IServiceCollection RegisterMediatrAndPipelines(this IServiceCollection services)
    {
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(SendConfirmationEmailHandler).Assembly));
        
        return services;
    }

    public static IServiceCollection RegisterDomainServices(this IServiceCollection services)
    {
        services.AddTransient<ICreateEmailService, CreateEmailService>();
        
        return services;
    }

    public static IServiceCollection RegisterMassTransit(this IServiceCollection services)
    {
        services.AddMassTransit(x =>
        {
            x.UsingInMemory();
            
            
            x.AddRider(rider =>
            {
                rider.AddConsumer<ConfirmationTokenCreatedConsumer>();
                rider.AddConsumer<PasswordRecoverTokenCreatedConsumer>();
                
                rider.UsingKafka((context, k) =>
                {
                    k.Host("localhost:9092");
                    k.TopicEndpoint<ConfirmationTokenCreated>("confirmation-token-created-topic", "notification-consumer-group-1",
                        e =>
                        {
                            e.EnableAutoOffsetStore = false;
                            e.EnablePartitionEof = true;
                            e.AutoOffsetReset = AutoOffsetReset.Earliest;
                            e.CreateIfMissing();
                            e.UseKillSwitch(cfg => cfg.SetActivationThreshold(1).SetRestartTimeout(TimeSpan.FromMinutes(1)).SetTripThreshold(0.05).SetTrackingPeriod(TimeSpan.FromMinutes(1)));
                            e.UseMessageRetry(retry => retry.Interval(200, TimeSpan.FromSeconds(1)));
                            e.ConfigureConsumer<ConfirmationTokenCreatedConsumer>(context, c =>
                            {
                                // c.UseCircuitBreaker(cfg =>
                                // {
                                //     cfg.ActiveThreshold = 5;
                                //     cfg.ResetInterval = TimeSpan.FromSeconds(20);
                                //     cfg.Handle<NpgsqlException>();
                                // });
                                // c.UseDelayedRedelivery(cfg =>
                                // {
                                //     cfg.Interval(3, TimeSpan.FromSeconds(10));
                                //     cfg.Handle<NpgsqlException>();
                                // });
                            });
                        });
                    k.TopicEndpoint<PasswordRecoverTokenCreated>("password-recover-token-created-topic", "notification-consumer-group-1",
                        e =>
                        {
                            e.EnableAutoOffsetStore = false;
                            e.EnablePartitionEof = true;
                            e.AutoOffsetReset = AutoOffsetReset.Earliest;
                            e.CreateIfMissing();
                            e.UseKillSwitch(cfg => cfg.SetActivationThreshold(1).SetRestartTimeout(m: 1).SetTripThreshold(0.2).SetTrackingPeriod(m: 1));
                            e.UseMessageRetry(retry => retry.Interval(200, TimeSpan.FromSeconds(1)));
                            e.ConfigureConsumer<PasswordRecoverTokenCreatedConsumer>(context);
                        });
                });
            });
        });

        return services;
    }

    public static IServiceCollection RegisterFluentEmailAndSmtpSender(this IServiceCollection services,
        IConfiguration configuration)
    {
        var smtpOptions = configuration.GetSection("SmtpOptions").Get<SmtpOptions>();
        services.Configure<SmtpOptions>(configuration.GetSection("SmtpOptions"));
        
        services.AddFluentEmail(smtpOptions!.DefaultFromAddress)
            .AddSmtpSender(new SmtpClient
            {
                Host = smtpOptions.Host,
                Port = smtpOptions.Port,
                EnableSsl = false,
                Credentials = new NetworkCredential(smtpOptions.Username, smtpOptions.Password),
                DeliveryMethod = SmtpDeliveryMethod.Network
            });

        services.AddTransient<ISmtpSender, SmtpSender>();
        
        return services;
    }

    public static IServiceCollection RegisterSerilog(this IServiceCollection services,
        IConfiguration configuration)
    {
        var settings = configuration.GetSection("MongoSettings").Get<MongoSettings>();

        Log.Logger = new LoggerConfiguration()
            .WriteTo.Console(theme: AnsiConsoleTheme.Sixteen)
            .WriteTo.MongoDBBson(settings!.ConnectionString,
                "logs",
                LogEventLevel.Verbose,
                50,
                TimeSpan.FromSeconds(10))
            .CreateLogger();
        services.AddSerilog();

        return services;
    }

    public static IServiceCollection RegisterInbox(this IServiceCollection services)
    {
        services.AddTransient<IInbox, Inbox>();
        
        return services;
    }

    public static IServiceCollection RegisterInboxBackgroundJob(this IServiceCollection services)
    {
        services.AddQuartz(configure =>
        {
            var jobKey = new JobKey(nameof(InboxBackgroundJob));
            configure
                .AddJob<InboxBackgroundJob>(j => j.WithIdentity(jobKey))
                .AddTrigger(trigger => trigger.ForJob(jobKey)
                    .WithSimpleSchedule(schedule => schedule.WithIntervalInSeconds(3).RepeatForever()));
        });

        services.AddQuartzHostedService(options => options.WaitForJobsToComplete = true);
        
        return services;
    }

    public static IServiceCollection RegisterExceptionHandlerMiddleware(this IServiceCollection services)
    {
        services.AddTransient<ExceptionHandlerMiddleware>();

        return services;
    }

    public static IServiceCollection RegisterRetryPolicies(this IServiceCollection services)
    {
        services.AddTransient<PostgresRetryPolicy>();
        services.AddTransient<SmtpRetryPolicy>();
        
        return services;
    }
}