using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Users.API.Infrastructure.Jwt;

public class JwtConfig {
    public const string SectionName = "Jwt";

    [Required(ErrorMessage = "JWT Issuer is required.")]
    public string Issuer { get; init; } = string.Empty;

    [Required(ErrorMessage = "JWT Audience is required.")]
    public string Audience { get; init; } = string.Empty;

    [Required(ErrorMessage = "JWT SecretKey is required.")]
    [MinLength(32, ErrorMessage = "JWT SecretKey must be at least 32 characters.")]
    public string SecretKey { get; init; } = string.Empty;

    [Range(1, 1440, ErrorMessage = "TokenValidityInMinutes must be between 1 and 1440.")]
    public int TokenValidityInMinutes { get; init; } = 15;

    [Range(1, 365, ErrorMessage = "RefreshTokenValidityInDays must be between 1 and 365.")]
    public int RefreshTokenValidityInDays { get; init; } = 7;
}

public class JwtTokenGenerator {
    private readonly JwtConfig jwtConfig;
    
    public JwtTokenGenerator(IOptions<JwtConfig> jwtConfig) {
        this.jwtConfig = jwtConfig.Value;
    }

    public (string Token, DateTime ExpiresAt) GenerateAccessToken(Guid userId, IList<string> roles) {
        var claims = new List<Claim> {
            new(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
        
        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtConfig.SecretKey));
        
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var expiresAt = DateTime.UtcNow.AddMinutes(jwtConfig.TokenValidityInMinutes);
        
        var token = new JwtSecurityToken(
            issuer: jwtConfig.Issuer,
            audience: jwtConfig.Audience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials
        );

        return (new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
    }

    public (string Token, DateTime ExpiresAt) GenerateRefreshToken() {
        var randomNumber = new byte[32];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);
        var expiresAt = DateTime.UtcNow.AddDays(jwtConfig.RefreshTokenValidityInDays);
        return (Convert.ToBase64String(randomNumber), expiresAt);
    }
}