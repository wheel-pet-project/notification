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
            .RegisterDomainServices()
            .RegisterPostgresDataContext(configuration)
            .RegisterMediatrAndPipelines()
            .RegisterInbox()
            .RegisterInboxBackgroundJob()
            .RegisterMassTransit()
            .RegisterFluentEmailAndSmtpSender(configuration)
            .RegisterSerilog(configuration)
            .RegisterRetryPolicies()
            .RegisterExceptionHandlerMiddleware();
        
        var app = builder.Build();

        app.UseMiddleware<ExceptionHandlerMiddleware>();
        
        app.Run();
    }
}