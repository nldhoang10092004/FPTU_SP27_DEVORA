namespace Devora.Services.Authentication;

/// <summary>Where a request comes from. Stored with the session and in the audit log.</summary>
public record ClientInfo(string? IpAddress, string? UserAgent);
