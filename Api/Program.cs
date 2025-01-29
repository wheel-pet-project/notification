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
            .RegisterPostgresDataContext()
            .RegisterMediatrAndPipelines()
            .RegisterInbox()
            .RegisterInboxBackgroundJob()
            .RegisterMassTransit()
            .RegisterFluentEmailAndSmtpSender()
            .RegisterSerilog()
            .RegisterRetryPolicies()
            .RegisterExceptionHandlerMiddleware();
        
        var app = builder.Build();

        app.UseMiddleware<ExceptionHandlerMiddleware>();
        
        app.Run();
    }
}