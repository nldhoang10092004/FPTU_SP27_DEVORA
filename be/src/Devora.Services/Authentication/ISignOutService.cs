namespace Devora.Services.Authentication;

public interface ISignOutService
{
    Task SignOutAsync(Guid userId, Guid sessionId, ClientInfo clientInfo, CancellationToken cancellationToken);

    Task SignOutEverywhereAsync(Guid userId, ClientInfo clientInfo, CancellationToken cancellationToken);
}
