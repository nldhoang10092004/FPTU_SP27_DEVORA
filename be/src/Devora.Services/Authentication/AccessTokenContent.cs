namespace Devora.Services.Authentication;

/// <summary>What an access token says about its user. The values were correct when the token was issued.</summary>
public record AccessTokenContent(
    Guid UserId,
    Guid SessionId,
    Guid SecurityStamp,
    IReadOnlyCollection<string> RoleNames);
