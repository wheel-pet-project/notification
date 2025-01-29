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
using Npgsql;
using Quartz;
using Serilog;
using Serilog.Events;
using Serilog.Sinks.SystemConsole.Themes;
using To.NotificationKafkaEvents;

namespace Api;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection RegisterPostgresDataContext(this IServiceCollection services)
    {
        var dataSourceBuilder = new NpgsqlDataSourceBuilder
        {
            ConnectionStringBuilder =
            {
                ApplicationName = "Notification#" + Environment.MachineName,
                Host = Environment.GetEnvironmentVariable("POSTGRES_HOST") ?? "localhost",
                Port = int.Parse(Environment.GetEnvironmentVariable("POSTGRES_PORT") ?? "5420"),
                Database = Environment.GetEnvironmentVariable("POSTGRES_DB") ?? "notification_db",
                Username = Environment.GetEnvironmentVariable("POSTGRES_USER") ?? "postgres",
                Password = Environment.GetEnvironmentVariable("POSTGRES_PASSWORD") ?? "password"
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
                    k.Host(Environment.GetEnvironmentVariable("BOOTSTRAP_SERVERS"));
                    k.TopicEndpoint<ConfirmationTokenCreated>("confirmation-token-created-topic", 
                        "notification-consumer-group-1",
                        e =>
                        {
                            e.EnableAutoOffsetStore = false;
                            e.EnablePartitionEof = true;
                            e.AutoOffsetReset = AutoOffsetReset.Earliest;
                            e.CreateIfMissing();
                            e.UseKillSwitch(cfg =>
                                cfg.SetActivationThreshold(1).SetRestartTimeout(TimeSpan.FromMinutes(1))
                                    .SetTripThreshold(0.05).SetTrackingPeriod(TimeSpan.FromMinutes(1)));
                            e.UseMessageRetry(retry => retry.Interval(200, TimeSpan.FromSeconds(1)));
                            e.ConfigureConsumer<ConfirmationTokenCreatedConsumer>(context);
                        });
                    k.TopicEndpoint<PasswordRecoverTokenCreated>("password-recover-token-created-topic", 
                        "notification-consumer-group-1",
                        e =>
                        {
                            e.EnableAutoOffsetStore = false;
                            e.EnablePartitionEof = true;
                            e.AutoOffsetReset = AutoOffsetReset.Earliest;
                            e.CreateIfMissing();
                            e.UseKillSwitch(cfg =>
                                cfg.SetActivationThreshold(1).SetRestartTimeout(TimeSpan.FromMinutes(1))
                                    .SetTripThreshold(0.05).SetTrackingPeriod(TimeSpan.FromMinutes(1)));
                            e.UseMessageRetry(retry => retry.Interval(200, TimeSpan.FromSeconds(1)));
                            e.ConfigureConsumer<PasswordRecoverTokenCreatedConsumer>(context);
                        });
                });
            });
        });

        return services;
    }

    public static IServiceCollection RegisterFluentEmailAndSmtpSender(this IServiceCollection services)
    {
        Console.WriteLine(Environment.GetEnvironmentVariable("SMTP_HOST")!);
        services.AddFluentEmail(Environment.GetEnvironmentVariable("SMTP_DEFAULT_FROM_ADDRESS"))
            .AddSmtpSender(new SmtpClient
            {
                Host = Environment.GetEnvironmentVariable("SMTP_HOST")!,
                Port = int.Parse(Environment.GetEnvironmentVariable("SMTP_PORT")!),
                EnableSsl = false,
                Credentials = new NetworkCredential(
                    Environment.GetEnvironmentVariable("SMTP_USER"), 
                    Environment.GetEnvironmentVariable("SMTP_PASSWORD")),
                DeliveryMethod = SmtpDeliveryMethod.Network
            });

        services.AddTransient<ISmtpSender, SmtpSender>();
        
        return services;
    }

    public static IServiceCollection RegisterSerilog(this IServiceCollection services)
    { 
        Log.Logger = new LoggerConfiguration()
            .WriteTo.Console(theme: AnsiConsoleTheme.Sixteen)
            .WriteTo.MongoDBBson(Environment.GetEnvironmentVariable("MONGO_CONNECTION_STRING")!,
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