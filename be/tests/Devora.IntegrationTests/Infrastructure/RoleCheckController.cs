using Devora.Api.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Devora.IntegrationTests.Infrastructure;

/// <summary>Exists only in the tests: one endpoint per role policy.</summary>
[ApiController]
[Route("test/roles")]
public class RoleCheckController : ControllerBase
{
    [HttpGet("buyer")]
    [Authorize(Policy = AuthorizationPolicies.Buyer)]
    public IActionResult BuyerOnly()
    {
        return NoContent();
    }

    [HttpGet("seller")]
    [Authorize(Policy = AuthorizationPolicies.Seller)]
    public IActionResult SellerOnly()
    {
        return NoContent();
    }

    [HttpGet("admin")]
    [Authorize(Policy = AuthorizationPolicies.Admin)]
    public IActionResult AdminOnly()
    {
        return NoContent();
    }
}
