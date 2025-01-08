using Api.Middlewares;
using Api.Settings;
using Core.Ports.Postgres;
using Infrastructure.Adapters.Postgres;
using Infrastructure.Adapters.Postgres.Inbox;
using Infrastructure.Settings;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Quartz;
using Serilog;
using Serilog.Events;
using Serilog.Sinks.SystemConsole.Themes;

namespace Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddPostgresDataContext(this IServiceCollection services, 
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

    public static IServiceCollection ConfigureFluentEmail(this IServiceCollection services,
        IConfiguration configuration)
    {
        var smtpSettings = configuration.GetSection("SmtpSettings").Get<SmtpSettings>();
        
        services.AddFluentEmail(smtpSettings!.DefaultFromAddress)
            .AddSmtpSender(
                smtpSettings.Host, smtpSettings.Port, smtpSettings.Username, smtpSettings.Password);
        
        return services;
    }

    public static IServiceCollection ConfigureSerilog(this IServiceCollection services,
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

    public static IServiceCollection AddInbox(this IServiceCollection services)
    {
        services.AddScoped<IInbox, Inbox>();
        
        return services;
    }

    public static IServiceCollection AddInboxBackgroundJob(this IServiceCollection services)
    {
        services.AddQuartz(configure =>
        {
            var jobKey = new JobKey(nameof(InboxBackgroundJob));
            configure
                .AddJob<InboxBackgroundJob>(j => j.WithIdentity(jobKey))
                .AddTrigger(trigger => trigger.ForJob(jobKey)
                    .WithSimpleSchedule(schedule => schedule.WithIntervalInSeconds(2).RepeatForever()));
        });

        services.AddQuartzHostedService(options => options.WaitForJobsToComplete = true);
        
        return services;
    }

    public static IServiceCollection AddExceptionHandlerMiddleware(this IServiceCollection services)
    {
        services.AddTransient<ExceptionHandlerMiddleware>();

        return services;
    }

    public static IServiceCollection AddRetryPolicies(this IServiceCollection services)
    {
        services.AddTransient<PostgresRetryPolicy>();
        services.AddTransient<SmtpRetryPolicy>();
        
        return services;
    }
}