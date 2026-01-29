using PlantAPI.VSA.Shared.Enums;

namespace PlantAPI.VSA.Shared.Entities;

public class User : BaseEntity
{
    public string Username  { get; set; } = String.Empty;
    public string PasswordHash { get; set; } = String.Empty;
    public string Email  { get; set; } = String.Empty;
    public string RefreshToken { get; set; } = String.Empty;
    public DateTime RefreshTokenExpiry { get; set; }
    public UserRole Role { get; set; }
    public DateTime LastLogin { get; set; }
    public Plant? Plant { get; set; }
}