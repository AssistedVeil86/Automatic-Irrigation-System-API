using PlantAPI.VSA.Features.Authentication.Login;
using PlantAPI.VSA.Features.Authentication.Logout;
using PlantAPI.VSA.Features.Authentication.RefreshTokens;
using PlantAPI.VSA.Features.Authentication.Register;
using PlantAPI.VSA.Features.Authentication.ResetPassword;
using PlantAPI.VSA.Features.Lectures.GetLastEight;
using PlantAPI.VSA.Features.Lectures.GetPaginated;
using PlantAPI.VSA.Features.Lectures.SendLecturesToClient;
using PlantAPI.VSA.Features.Plant.Create;
using PlantAPI.VSA.Features.Plant.GetById;
using PlantAPI.VSA.Features.Plant.Update;
using PlantAPI.VSA.Infrastructure.Auth;

namespace PlantAPI.VSA.Infrastructure.Extensions;

public static class ServiceExtensions
{
    public static IServiceCollection RegisterServices(this IServiceCollection services)
    {
        services.AddScoped<TokenService>();
        services.AddScoped<PasswordHasher>();

        return services;
    }
}