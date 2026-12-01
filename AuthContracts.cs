using System.ComponentModel.DataAnnotations;

namespace Chapter.Application.Auth;

public sealed class RegisterRequest
{
    [Required, EmailAddress, StringLength(254)]
    public string Email { get; init; } = string.Empty;
    [Required, StringLength(128, MinimumLength = 12)]
    public string Password { get; init; } = string.Empty;
}

public sealed class LoginRequest
{
    [Required, EmailAddress, StringLength(254)]
    public string Email { get; init; } = string.Empty;
    [Required, StringLength(128, MinimumLength = 12)]
    public string Password { get; init; } = string.Empty;
}

public sealed record AuthResponse(string AccessToken, string TokenType, DateTimeOffset ExpiresAtUtc, string Email, string Role);
public sealed record TokenUser(int Id, string Email, bool IsAdmin);
