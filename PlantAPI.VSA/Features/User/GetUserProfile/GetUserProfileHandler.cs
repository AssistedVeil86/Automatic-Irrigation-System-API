using PlantAPI.VSA.Infrastructure.Data;
using PlantAPI.VSA.Shared.Exceptions;

namespace PlantAPI.VSA.Features.User.GetUserProfile;

public class GetUserProfileHandler
{
    private readonly PlantsDbContext _context;

    public GetUserProfileHandler(PlantsDbContext context)
    {
        _context = context;
    }

    public async Task<UserProfileResponse> HandleAsync(int userId)
    {
        var user = await _context.Users.FindAsync(userId);
        
        if (user is null)
            throw new CustomNotFoundException("User does not exist");

        var profileResponse = new UserProfileResponse()
        {
            Username = user.Username,
            Email = user.Email,
            CreatedAt = user.CreatedAt
        };
        
        return  profileResponse;
    }
}