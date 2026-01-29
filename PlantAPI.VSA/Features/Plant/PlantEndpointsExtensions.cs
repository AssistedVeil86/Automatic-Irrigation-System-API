using PlantAPI.VSA.Features.Plant.Create;
using PlantAPI.VSA.Features.Plant.GetById;
using PlantAPI.VSA.Features.Plant.GetUserPlant;
using PlantAPI.VSA.Features.Plant.Update;
using PlantAPI.VSA.Infrastructure.Filters;

namespace PlantAPI.VSA.Features.Plant;

public static class PlantEndpointsExtensions
{
    public static IServiceCollection RegisterPlantHandlers(this IServiceCollection services)
    {
        services.AddScoped<CreatePlantHandler>();
        services.AddScoped<UpdatePlantHandler>();
        services.AddScoped<GetPlantByIdHandler>();
        services.AddScoped<GetUserPlantHandler>();

        return services;
    }
    
    public static WebApplication MapPlantEndpoints(this WebApplication app)
    {
        var plantGroup = app.MapGroup("api/plants")
            .WithTags("Plants")
            .AddEndpointFilter<ExceptionFilter>()
            .AddEndpointFilter<LoggingFilter>()
            .RequireAuthorization();

        plantGroup.MapCreatePlantEndpoint();
        plantGroup.MapUpdatePlantEndpoint();
        plantGroup.MapGetPlantByIdEndpoint();
        plantGroup.MapGetUserPlantEndpoint();

        return app;
    }
}