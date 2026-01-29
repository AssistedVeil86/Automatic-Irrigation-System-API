using PlantAPI.VSA.Infrastructure.Data;
using PlantAPI.VSA.Shared.Exceptions;

namespace PlantAPI.VSA.Features.Authentication.Logout;

public class LogoutHandler
{
    private readonly PlantsDbContext _context;

    public LogoutHandler(PlantsDbContext context)
    {
        _context = context;
    }

    public async Task<bool> HandleAsync(int userId)
    {
        var user = await _context.Users.FindAsync(userId);

        if (user is null)
            throw new CustomNotFoundException("User was not found");
        
        user.RefreshToken = String.Empty;
        user.RefreshTokenExpiry = DateTime.MinValue;
        
        _context.Users.Update(user);
        return true;
    }
}