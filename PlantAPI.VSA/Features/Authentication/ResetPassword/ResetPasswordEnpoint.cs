using PlantAPI.VSA.Infrastructure.Extensions;

namespace PlantAPI.VSA.Features.Authentication.ResetPassword;

public static class ResetPasswordEndpoint
{
    public static RouteGroupBuilder MapResetPasswordEndpoint(this RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapPost("ResetPassword", async (ResetPasswordRequest request, ResetPasswordHandler handler) =>
        {
            var result = await handler.HandleAsync(request);
            return Results.Ok(result);
        })
            .WithName("ResetPassword")
            .Produces(StatusCodes.Status200OK)
            .WithRequestValidation<ResetPasswordRequest>();

        return groupBuilder;
    }
}