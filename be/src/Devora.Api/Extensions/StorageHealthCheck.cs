using Devora.Services.Storage;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Devora.Api.Extensions;

internal sealed class StorageHealthCheck(IServiceProvider services) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        // Resolve here so invalid storage settings also use the registered failure status.
        var storage = services.GetRequiredService<IObjectStorage>();
        await storage.CheckPrivateBucketAsync(cancellationToken);
        return HealthCheckResult.Healthy();
    }
}
