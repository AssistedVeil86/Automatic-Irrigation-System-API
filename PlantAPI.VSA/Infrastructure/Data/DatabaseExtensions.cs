using Microsoft.EntityFrameworkCore;

namespace PlantAPI.VSA.Infrastructure.Data;

public static class DatabaseExtensions
{
    public static IServiceCollection RegisterDbContext(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        
        services.AddDbContext<PlantsDbContext>(options => options.UseSqlServer(connectionString));
        return services;
    }
}