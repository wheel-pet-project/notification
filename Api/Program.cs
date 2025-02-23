namespace Api;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        var services = builder.Services;
        
        // Extensions
        services
            .RegisterDomainServices()
            .RegisterPostgresDataContext()
            .RegisterRepository()
            .RegisterMediatrAndPipelines()
            .RegisterInbox()
            .RegisterInboxBackgroundJob()
            .RegisterMassTransit()
            .RegisterFluentEmailAndSmtpSender()
            .RegisterSerilog()
            .RegisterRetryPolicies();
        
        var app = builder.Build();

        app.UseMiddleware<ExceptionHandlerMiddleware>();
        
        app.Run();
    }
}