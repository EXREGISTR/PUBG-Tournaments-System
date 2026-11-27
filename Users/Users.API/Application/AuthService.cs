using System.Security;
using System.Security.Cryptography;
using System.Text;
using JwtAuth;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Users.API.Application.DTOs;
using Users.API.Entities;
using Users.API.Infrastructure;
using Users.API.Infrastructure.Database;
using Users.API.Infrastructure.Jwt;

namespace Users.API.Application;

public class AuthService(
    AppDbContext dbContext,
    UserManager<ApplicationUser> userManager,
    JwtTokenGenerator jwtTokenGenerator) {
    public async Task<AuthResponse> Register(RegisterRequest request, CancellationToken cancellationToken) {
        var existingUser = await userManager.FindByNameAsync(request.Username);
        if (existingUser != null) {
            throw new InvalidOperationException("User with this username already exists.");
        }

        var user = new ApplicationUser {
            Id = Guid.CreateVersion7(),
            UserName = request.Username,
        };

        var createResult = await userManager.CreateAsync(user, request.Password);
        if (!createResult.Succeeded) {
            var errors = string.Join("; ", createResult.Errors.Select(e => e.Description));
            throw new InvalidOperationException(errors);
        }
        
        await userManager.AddToRoleAsync(user, nameof(UserRole.User));
        
        return await Auth(user, cancellationToken);
    }
    
    public async Task<AuthResponse> Login(LoginRequest request, CancellationToken cancellationToken) {
        var user = await userManager.FindByNameAsync(request.Username);
        if (user == null || !await userManager.CheckPasswordAsync(user, request.Password)) {
            throw new UnauthorizedAccessException("Invalid credentials");
        }

        return await Auth(user, cancellationToken);
    }

    public async Task<AuthResponse> Refresh(string refreshTokenString, CancellationToken cancellationToken) {
        var tokenHash = HashToken(refreshTokenString);
        var storedToken = await dbContext.RefreshTokens.FirstOrDefaultAsync(
            token => token.TokenHash == tokenHash && !token.IsRevoked, cancellationToken);

        if (storedToken == null || storedToken.ExpiresAt <= DateTime.UtcNow) {
            throw new SecurityException("Invalid or expired refresh token.");
        }

        var user = await userManager.Users.FirstOrDefaultAsync(user => user.Id == storedToken.UserId, cancellationToken);

        if (user == null) {
            throw new InvalidOperationException("User not found");
        }
        
        storedToken.IsRevoked = true;
        
        return await Auth(user, cancellationToken);
    }

    private async Task<AuthResponse> Auth(
        ApplicationUser user, CancellationToken cancellationToken) {
        var roles = await userManager.GetRolesAsync(user);
        var accessToken = jwtTokenGenerator.GenerateAccessToken(user.Id, roles);
        var refreshToken = jwtTokenGenerator.GenerateRefreshToken();
        
        dbContext.RefreshTokens.Add(new RefreshToken {
            UserId = user.Id,
            TokenHash = HashToken(refreshToken.Token),
            ExpiresAt = refreshToken.ExpiresAt
        });
        
        await dbContext.SaveChangesAsync(cancellationToken);

        return new AuthResponse(accessToken.Token, refreshToken.Token, accessToken.ExpiresAt);
    }

    public async Task LogoutAsync(string refreshTokenString) {
        var tokenHash = HashToken(refreshTokenString);
        var storedToken = await dbContext.RefreshTokens.FirstOrDefaultAsync(token => token.TokenHash == tokenHash);
        
        if (storedToken != null) {
            storedToken.IsRevoked = true;
            await dbContext.SaveChangesAsync();
        }
    }

    private static string HashToken(string token) {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        return Convert.ToBase64String(bytes);
    }
}