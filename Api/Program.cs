using Api.Extensions;
using Api.Middlewares;

namespace Api;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        var services = builder.Services;
        var configuration = builder.Configuration;
        
        // Extensions
        services
            .AddPostgresDataContext(configuration)
            .AddInbox()
            .AddInboxBackgroundJob()
            .ConfigureSerilog(configuration)
            .ConfigureFluentEmail(configuration)
            .AddRetryPolicies()
            .AddExceptionHandlerMiddleware();
        
        var app = builder.Build();

        app.UseMiddleware<ExceptionHandlerMiddleware>();
        
        app.Run();
    }
}