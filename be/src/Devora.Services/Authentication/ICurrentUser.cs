namespace Devora.Services.Authentication;

/// <summary>
/// The signed-in user of the current request. Identity always comes from here, never from request data.
/// Reading an identifier without a signed-in user throws, so use it only behind an authorization policy.
/// </summary>
public interface ICurrentUser
{
    Guid UserId { get; }

    Guid SessionId { get; }

    bool IsInRole(string roleName);
}
