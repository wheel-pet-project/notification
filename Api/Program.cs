namespace Api;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        
        // Extensions
        builder.Services.AddFluentEmail("carsharing.petproj@yandex.ru")
            .AddSmtpSender("smtp.yandex.ru", 465, "carsharing.petproj", "kagmYt-3vexqy-quxwyv");
        
        
        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();

        app.Run();
    }
}