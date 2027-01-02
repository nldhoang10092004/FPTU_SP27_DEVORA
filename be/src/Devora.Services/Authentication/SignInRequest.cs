using System.ComponentModel.DataAnnotations;

namespace Devora.Services.Authentication;

public record SignInRequest
{
    [Required]
    [MaxLength(320)]
    public string EmailOrUsername { get; init; } = string.Empty;

    [Required]
    [MaxLength(128)]
    public string Password { get; init; } = string.Empty;

    /// <summary>"WEB" or "MOBILE".</summary>
    [Required]
    [AllowedValues(ClientTypes.Web, ClientTypes.Mobile)]
    public string ClientType { get; init; } = string.Empty;

    [MaxLength(200)]
    public string? DeviceName { get; init; }
}
