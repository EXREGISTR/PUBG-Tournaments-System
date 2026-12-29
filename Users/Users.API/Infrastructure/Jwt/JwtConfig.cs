using System.ComponentModel.DataAnnotations;

namespace Users.API.Infrastructure.Jwt;

public class JwtConfig {
    [Required]
    public string Issuer { get; init; } = string.Empty;

    [Required]
    public string Audience { get; init; } = string.Empty;

    [Required]
    [MinLength(32, ErrorMessage = "JWT SecretKey must be at least 32 characters.")]
    public string SecretKey { get; init; } = string.Empty;

    [Range(1, 1440)]
    public int TokenValidityInMinutes { get; init; } = 15;

    [Range(1, 365)]
    public int RefreshTokenValidityInDays { get; init; } = 7;
}