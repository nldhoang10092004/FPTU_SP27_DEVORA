namespace Devora.Services.Authentication;

public record AccessToken(string Value, DateTime ExpiresAt);
