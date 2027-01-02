using Devora.Api.Authentication;
using Devora.Api.Contracts;
using Devora.Services.Authentication;
using Devora.Services.ProductVersions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Devora.Api.Controllers;

[ApiController]
[Route("api/seller/products/{productId:guid}/versions")]
[Authorize(Policy = AuthorizationPolicies.Seller)]
public class SellerProductVersionsController(
    IProductVersionService productVersionService,
    ICurrentUser currentUser) : ControllerBase
{
    private const long OtherFormFieldsInBytes = 1024 * 1024;

    private const long MaxRequestSizeInBytes =
        ProductVersionLimits.MaxFiles * ProductVersionLimits.MaxFileSizeInBytes + OtherFormFieldsInBytes;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProductVersionDto>>> GetVersions(
        Guid productId,
        CancellationToken cancellationToken)
    {
        var versions = await productVersionService.GetVersionsAsync(
            currentUser.UserId,
            productId,
            cancellationToken);

        return Ok(versions);
    }

    [HttpPost]
    [RequestSizeLimit(MaxRequestSizeInBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = MaxRequestSizeInBytes)]
    public async Task<ActionResult<ProductVersionDto>> UploadVersion(
        Guid productId,
        [FromForm] UploadVersionForm form,
        CancellationToken cancellationToken)
    {
        var version = await productVersionService.UploadAsync(
            currentUser.UserId,
            productId,
            form.ToNewVersion(),
            cancellationToken);

        return CreatedAtAction(nameof(GetVersions), new { productId }, version);
    }
}
