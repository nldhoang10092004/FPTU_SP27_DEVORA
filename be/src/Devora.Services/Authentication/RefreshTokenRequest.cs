using System.ComponentModel.DataAnnotations;

namespace Devora.Services.Authentication;

public record RefreshTokenRequest
{
    [Required]
    [MaxLength(200)]
    public string RefreshToken { get; init; } = string.Empty;
}
