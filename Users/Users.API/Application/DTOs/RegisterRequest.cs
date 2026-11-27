using System.ComponentModel.DataAnnotations;

namespace Users.API.Application.DTOs;

public record RegisterRequest(
    [Required(ErrorMessage = "Username is required.")]
    string Username,
    
    [Required(ErrorMessage = "Password is required.")]
    string Password);