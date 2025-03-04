namespace Api;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        var services = builder.Services;

        services.AddGrpc();
        
        // Extensions
        services
            .RegisterDomainServices()
            .RegisterPostgresContextAndDataSource()
            .RegisterRepository()
            .RegisterMediatrAndPipelines()
            .RegisterInbox()
            .RegisterInboxBackgroundJob()
            .RegisterMassTransit()
            .RegisterFluentEmailAndSmtpSender()
            .RegisterSerilog()
            .RegisterRetryPolicies()
            .RegisterHealthCheckV1();

        var app = builder.Build();

        app.MapGrpcHealthChecksService();

        app.Run();
    }
}