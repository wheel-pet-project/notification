using Infrastructure.Adapters.Postgres;
using Microsoft.EntityFrameworkCore;

namespace Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddPostgres(this IServiceCollection services, 
        IConfiguration configuration)
    {
        configuration.GetConnectionString("ConnectionString");
        services.AddDbContext<DataContext>(options => options.UseNpgsql(
            configuration.GetConnectionString("ConnectionString")));
        
        return services;
    }
}