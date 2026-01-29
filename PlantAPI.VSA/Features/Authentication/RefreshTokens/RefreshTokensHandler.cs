using Microsoft.EntityFrameworkCore;
using PlantAPI.VSA.Infrastructure.Auth;
using PlantAPI.VSA.Infrastructure.Data;
using PlantAPI.VSA.Shared.DTOs;
using PlantAPI.VSA.Shared.Entities;
using PlantAPI.VSA.Shared.Exceptions;

namespace PlantAPI.VSA.Features.Authentication.RefreshTokens;

public class RefreshTokensHandler
{
    private readonly PlantsDbContext _context;
    private readonly TokenService _tokenService;

    public RefreshTokensHandler(PlantsDbContext context, TokenService tokenService)
    {
        _context = context;
        _tokenService = tokenService;
    }

    public async Task<TokenResponse> HandleAsync(RefreshTokensRequest request)
    {
        var principal = _tokenService.GetPrincipalFromExpiredToken(request.AccessToken);
        var username = principal.Identity?.Name;
        
        var user = await _context.Users.SingleOrDefaultAsync(u => u.Username == username);
        
        if (user is null)
            throw new CustomNotFoundException($"User with username {username} was not found");

        var newAccessToken = _tokenService.CreateToken(user);
        var newRefreshToken = _tokenService.CreateRefreshToken();

        user.RefreshToken = newRefreshToken;
        
        _context.Users.Update(user);
        await _context.SaveChangesAsync();

        return MapTokenResponse(newAccessToken, newRefreshToken, user);
    }
    
    private TokenResponse MapTokenResponse(string accessToken, string refreshToken, Shared.Entities.User  user)
    {
        return new TokenResponse()
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            RefreshTokenExpiryTime = user.RefreshTokenExpiry,
            AccessTokenExpiryTime = _tokenService.GetExpirationDate()
        };
    }
}