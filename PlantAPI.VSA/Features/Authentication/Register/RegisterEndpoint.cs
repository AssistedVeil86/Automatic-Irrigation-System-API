using PlantAPI.VSA.Infrastructure.Extensions;

namespace PlantAPI.VSA.Features.Authentication.Register;

public static class RegisterEndpoint
{
    public static RouteGroupBuilder MapRegisterEndpoint(this RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapPost("register", async (RegisterRequest registerRequest, RegisterHandler handler) => 
            {
                var response = await handler.HandleAsync(registerRequest);
                return Results.Created(nameof(MapRegisterEndpoint), response); 
            })
            .WithName("Register")
            .Produces<RegisterResponse>(StatusCodes.Status201Created)
            .WithRequestValidation<RegisterRequest>();
        
        return groupBuilder;
    }
}