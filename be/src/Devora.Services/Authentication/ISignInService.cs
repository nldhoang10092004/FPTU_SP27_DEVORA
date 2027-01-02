namespace Devora.Services.Authentication;

public interface ISignInService
{
    /// <exception cref="Common.BusinessException">The credentials are wrong or the account cannot sign in.</exception>
    Task<AuthenticationTokensDto> SignInAsync(
        SignInRequest request,
        ClientInfo clientInfo,
        CancellationToken cancellationToken);
}
