using PlantAPI.VSA.Features.Plant.GetUserPlant;
using PlantAPI.VSA.Features.User.GetUserProfile;
using PlantAPI.VSA.Infrastructure.Filters;

namespace PlantAPI.VSA.Features.User;

public static class UserEndpointsExtension
{
    public static IServiceCollection RegisterUserHandlers(this IServiceCollection services)
    {
        services.AddScoped<GetUserProfileHandler>();

        return services;
    }

    public static WebApplication MapUserEndpoints(this WebApplication app)
    {
        var userGroup = app.MapGroup("api/user")
            .WithTags("User")
            .AddEndpointFilter<ExceptionFilter>()
            .AddEndpointFilter<LoggingFilter>()
            .RequireAuthorization();

        userGroup.MapGetUserProfileEndpoint();
        
        return app;
    }
}