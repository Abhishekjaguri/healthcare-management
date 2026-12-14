using System.ComponentModel.DataAnnotations;

namespace HealthCare.Application.Features.Auth;

public class LoginRequest
{
    [Required, EmailAddress] public string Email { get; init; } = string.Empty;
    [Required] public string Password { get; init; } = string.Empty;
}

public record AuthResponse(string Token, string FullName, string Email, string Role);
