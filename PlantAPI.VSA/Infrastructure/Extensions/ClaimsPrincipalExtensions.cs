using System.Security.Claims;
using PlantAPI.VSA.Shared.Exceptions;

namespace PlantAPI.VSA.Infrastructure.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static int GetUserId(this ClaimsPrincipal user)
    {
        var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier);

        if (userIdClaim is null || !int.TryParse(userIdClaim.Value, out int userId))
        {
            throw new InvalidAuthException("User not authenticated");
        }

        return userId;
    }
}