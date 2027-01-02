namespace Devora.Services.Authentication;

public interface ITokenRefreshService
{
    /// <exception cref="Common.BusinessException">The token or its session can no longer be used.</exception>
    Task<AuthenticationTokensDto> RefreshAsync(
        string rawRefreshToken,
        ClientInfo clientInfo,
        CancellationToken cancellationToken);
}
