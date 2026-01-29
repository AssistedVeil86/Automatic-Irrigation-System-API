namespace PlantAPI.VSA.Features.User.GetUserProfile;

public sealed record UserProfileResponse
{
    public string Username { get; init; } = String.Empty;
    public string Email { get; init; } = String.Empty;
    public DateTime CreatedAt { get; init; }
}