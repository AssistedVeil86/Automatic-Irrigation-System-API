using Microsoft.EntityFrameworkCore;
using PlantAPI.VSA.Infrastructure.Auth;
using PlantAPI.VSA.Infrastructure.Data;
using PlantAPI.VSA.Shared.DTOs;
using PlantAPI.VSA.Shared.Exceptions;

namespace PlantAPI.VSA.Features.Authentication.Login;

public class LoginHandler
{
    private readonly PlantsDbContext _context;
    private readonly TokenService _tokenService;
    private readonly PasswordHasher _passwordHasher;

    public LoginHandler(PlantsDbContext context, TokenService tokenService, PasswordHasher passwordHasher)
    {
        _context = context;
        _tokenService = tokenService;
        _passwordHasher = passwordHasher;
    }

    public async Task<TokenResponse> HandleAsync(LoginRequest loginRequest)
    {
        var user = await _context.Users.SingleOrDefaultAsync(u => u.Email == loginRequest.Email);

        if (user is null)
            throw new CustomNotFoundException($"User with Email {loginRequest.Email} not found");

        if (!_passwordHasher.VerifyPassword(loginRequest.Password, user.PasswordHash))
            throw new InvalidAuthException("Password is Incorrect");

        var accessToken = _tokenService.CreateToken(user);
        var refreshToken = _tokenService.CreateRefreshToken();
        
        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiry = DateTime.Now.AddDays(7);
        user.LastLogin = DateTime.Now;
        
        await _context.SaveChangesAsync();

        return MapTokenResponse(accessToken, refreshToken);
    }

    private TokenResponse MapTokenResponse(string accessToken, string refreshToken)
    {
        return new TokenResponse()
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            RefreshTokenExpiryTime = DateTime.Now.AddDays(7),
            AccessTokenExpiryTime = _tokenService.GetExpirationDate()
        };
    }
}