using System.ComponentModel.DataAnnotations;

namespace Users.API.Application.DTOs;

public record RefreshTokenRequest(
    [Required(ErrorMessage = "Refresh token is required.")]
    string RefreshToken);