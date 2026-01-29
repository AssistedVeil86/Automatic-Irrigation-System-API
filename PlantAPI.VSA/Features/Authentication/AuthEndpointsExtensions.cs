using PlantAPI.VSA.Features.Authentication.Login;
using PlantAPI.VSA.Features.Authentication.Logout;
using PlantAPI.VSA.Features.Authentication.RefreshTokens;
using PlantAPI.VSA.Features.Authentication.Register;
using PlantAPI.VSA.Features.Authentication.ResetPassword;
using PlantAPI.VSA.Infrastructure.Filters;

namespace PlantAPI.VSA.Features.Authentication;

public static class AuthEndpointsExtensions
{
    public static IServiceCollection RegisterAuthHandlers(this IServiceCollection services)
    {
        services.AddScoped<LoginHandler>();
        services.AddScoped<RegisterHandler>();
        services.AddScoped<ResetPasswordHandler>();
        services.AddScoped<RefreshTokensHandler>();
        services.AddScoped<LogoutHandler>();
        
        return services;
    }
    
    public static WebApplication MapAuthEndpoints(this WebApplication app)
    {
        var authGroup = app.MapGroup("api/auth")
            .WithTags("Authorization")
            .AddEndpointFilter<ExceptionFilter>()
            .AddEndpointFilter<LoggingFilter>();

        authGroup.MapLoginEndpoint();
        authGroup.MapRegisterEndpoint();
        authGroup.MapResetPasswordEndpoint();
        authGroup.MapRefreshTokensEndpoint();
        authGroup.MapLogoutEndpoint();

        return app;
    }
}