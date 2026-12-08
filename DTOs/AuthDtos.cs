using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace GameApi.DTOs;

public sealed class RegisterRequest
{
    [Required]
    [StringLength(50, MinimumLength = 3)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 6)]
    public string Password { get; set; } = string.Empty;
}

public sealed class LoginRequest
{
    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}

public sealed record AccountResponse(int Id, string Username, string Role, string AccountCode, int Balance, DateTime CreatedAt);
public sealed record LoginResponse(string Token, string Username, string Role);

[JsonConverter(typeof(MeResponseConverter))]
public sealed record MeResponse(int Id, string Username, string Role, string AccountCode, int Balance, DateTime CreatedAt);

public sealed class ChangePasswordRequest
{
    [Required]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 6)]
    public string NewPassword { get; set; } = string.Empty;
}