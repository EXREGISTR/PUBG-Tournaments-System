namespace Users.API.Application.DTOs;

public record AuthResponse(
    string AccessToken,
    string RefreshToken, 
    DateTime AccessTokenExpiresAt);