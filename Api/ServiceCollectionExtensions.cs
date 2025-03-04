using System.Net;
using System.Net.Mail;
using Api.Adapters.Kafka;
using Confluent.Kafka;
using Core.Application.UseCases.AddAccountContactsAndSendConfirmationEmail;
using Core.Domain.Services;
using Core.Ports.Postgres;
using Core.Ports.Smtp;
using From.IdentityKafkaEvents;
using Infrastructure.Adapters.Postgres;
using Infrastructure.Adapters.Postgres.Inbox;
using Infrastructure.Adapters.Postgres.Repositories;
using Infrastructure.Adapters.Smtp;
using Infrastructure.Settings;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Quartz;
using Serilog;
using Serilog.Events;
using Serilog.Sinks.SystemConsole.Themes;

namespace Api;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection RegisterPostgresContextAndDataSource(this IServiceCollection services)
    {
        services.AddScoped<NpgsqlDataSource>(_ =>
        {
            var dataSourceBuilder = new NpgsqlDataSourceBuilder
            {
                ConnectionStringBuilder =
                {
                    ApplicationName = "Vehicle_fleet#" + Environment.MachineName,
                    Host = Environment.GetEnvironmentVariable("POSTGRES_HOST") ?? "localhost",
                    Port = int.Parse(Environment.GetEnvironmentVariable("POSTGRES_PORT") ?? "5440"),
                    Database = Environment.GetEnvironmentVariable("POSTGRES_DB") ?? "vehiclefleet_db",
                    Username = Environment.GetEnvironmentVariable("POSTGRES_USER") ?? "postgres",
                    Password = Environment.GetEnvironmentVariable("POSTGRES_PASSWORD") ?? "password",
                    BrowsableConnectionString = false
                }
            };

            return dataSourceBuilder.Build();
        });

        var serviceProvider = services.BuildServiceProvider();
        var dataSource = serviceProvider.GetRequiredService<NpgsqlDataSource>();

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
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(AddAccountContactsAndSendConfirmationEmailHandler).Assembly));

        return services;
    }

    public static IServiceCollection RegisterRepository(this IServiceCollection services)
    {
        services.AddTransient<IAccountContactsRepository, AccountContactsRepository>();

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
                rider.AddConsumer<AccountCreatedConsumer>();
                rider.AddConsumer<PasswordRecoverTokenCreatedConsumer>();

                rider.UsingKafka((context, k) =>
                {
                    k.Host((Environment.GetEnvironmentVariable("BOOTSTRAP_SERVERS") ?? "localhost:9092").Split("__"));
                    k.TopicEndpoint<AccountCreated>("account-created-topic",
                        "notification-consumer-group",
                        e =>
                        {
                            e.EnableAutoOffsetStore = false;
                            e.EnablePartitionEof = true;
                            e.AutoOffsetReset = AutoOffsetReset.Earliest;
                            e.CreateIfMissing();
                            e.UseKillSwitch(cfg =>
                                cfg.SetActivationThreshold(1)
                                    .SetRestartTimeout(TimeSpan.FromMinutes(1))
                                    .SetTripThreshold(0.05)
                                    .SetTrackingPeriod(TimeSpan.FromMinutes(1)));
                            e.UseMessageRetry(retry => retry.Interval(200, TimeSpan.FromSeconds(1)));
                            e.ConfigureConsumer<AccountCreatedConsumer>(context);
                        });
                    k.TopicEndpoint<PasswordRecoverTokenCreated>("password-recover-token-created-topic",
                        "notification-consumer-group",
                        e =>
                        {
                            e.EnableAutoOffsetStore = false;
                            e.EnablePartitionEof = true;
                            e.AutoOffsetReset = AutoOffsetReset.Earliest;
                            e.CreateIfMissing();
                            e.UseKillSwitch(cfg =>
                                cfg.SetActivationThreshold(1)
                                    .SetRestartTimeout(TimeSpan.FromMinutes(1))
                                    .SetTripThreshold(0.05)
                                    .SetTrackingPeriod(TimeSpan.FromMinutes(1)));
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
        services.AddFluentEmail(Environment.GetEnvironmentVariable("SMTP_DEFAULT_FROM_ADDRESS") ?? "default@mail.com")
            .AddSmtpSender(new SmtpClient
            {
                Host = Environment.GetEnvironmentVariable("SMTP_HOST") ?? "localhost",
                Port = int.Parse(Environment.GetEnvironmentVariable("SMTP_PORT") ?? "2525"),
                EnableSsl = false,
                Credentials = new NetworkCredential(
                    Environment.GetEnvironmentVariable("SMTP_USER") ?? "smtp",
                    Environment.GetEnvironmentVariable("SMTP_PASSWORD") ?? "password"),
                DeliveryMethod = SmtpDeliveryMethod.Network
            });

        services.AddTransient<ISmtpSender, SmtpSender>();

        return services;
    }

    public static IServiceCollection RegisterSerilog(this IServiceCollection services)
    {
        Log.Logger = new LoggerConfiguration()
            .WriteTo.Console(theme: AnsiConsoleTheme.Sixteen)
            .WriteTo.MongoDBBson(Environment.GetEnvironmentVariable("MONGO_CONNECTION_STRING")
                                 ?? "mongodb://carsharing:password@localhost:27017/notification?authSource=admin",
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

    public static IServiceCollection RegisterRetryPolicies(this IServiceCollection services)
    {
        services.AddTransient<SmtpRetryPolicy>();

        return services;
    }
    
    public static IServiceCollection RegisterHealthCheckV1(this IServiceCollection services)
    {
        var getConnectionString = () =>
        {
            var connectionBuilder = new NpgsqlConnectionStringBuilder
            {
                ApplicationName = "Vehicle_fleet#" + Environment.MachineName,
                Host = Environment.GetEnvironmentVariable("POSTGRES_HOST") ?? "localhost",
                Port = int.Parse(Environment.GetEnvironmentVariable("POSTGRES_PORT") ?? "5440"),
                Database = Environment.GetEnvironmentVariable("POSTGRES_DB") ?? "vehiclefleet_db",
                Username = Environment.GetEnvironmentVariable("POSTGRES_USER") ?? "postgres",
                Password = Environment.GetEnvironmentVariable("POSTGRES_PASSWORD") ?? "password",
                BrowsableConnectionString = false
            };

            return connectionBuilder.ConnectionString;
        };

        services.AddGrpcHealthChecks()
            .AddNpgSql(getConnectionString(), timeout: TimeSpan.FromSeconds(10))
            .AddKafka(cfg =>
                    cfg.BootstrapServers = (Environment.GetEnvironmentVariable("BOOTSTRAP_SERVERS")
                                            ?? "localhost:9092").Split("__")[0],
                timeout: TimeSpan.FromSeconds(10));

        return services;
    }
}