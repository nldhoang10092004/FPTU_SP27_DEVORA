using Devora.Api.Extensions;
using Devora.Services.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Devora.Api.Controllers;

[ApiController]
[Route("api/auth")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class AuthenticationController(
    ISignInService signInService,
    ITokenRefreshService tokenRefreshService,
    ISignOutService signOutService,
    ICurrentUser currentUser) : ControllerBase
{
    [HttpPost("sign-in")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthenticationTokensDto>> SignIn(
        SignInRequest request,
        CancellationToken cancellationToken)
    {
        var tokens = await signInService.SignInAsync(request, HttpContext.GetClientInfo(), cancellationToken);

        return Ok(tokens);
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthenticationTokensDto>> Refresh(
        RefreshTokenRequest request,
        CancellationToken cancellationToken)
    {
        var tokens = await tokenRefreshService.RefreshAsync(
            request.RefreshToken,
            HttpContext.GetClientInfo(),
            cancellationToken);

        return Ok(tokens);
    }

    [HttpPost("sign-out")]
    [Authorize]
    public async Task<IActionResult> SignOutCurrentSession(CancellationToken cancellationToken)
    {
        await signOutService.SignOutAsync(
            currentUser.UserId,
            currentUser.SessionId,
            HttpContext.GetClientInfo(),
            cancellationToken);

        return NoContent();
    }

    [HttpPost("sign-out-all")]
    [Authorize]
    public async Task<IActionResult> SignOutEverywhere(CancellationToken cancellationToken)
    {
        await signOutService.SignOutEverywhereAsync(
            currentUser.UserId,
            HttpContext.GetClientInfo(),
            cancellationToken);

        return NoContent();
    }
}
