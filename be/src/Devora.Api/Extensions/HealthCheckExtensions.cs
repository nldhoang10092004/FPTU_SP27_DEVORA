using Devora.Data;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Devora.Api.Extensions;

public static class HealthCheckExtensions
{
    private const string ReadyTag = "ready";

    public static IServiceCollection AddApiHealthChecks(this IServiceCollection services)
    {
        services.AddHealthChecks()
            .AddDbContextCheck<DevoraDbContext>("database", tags: [ReadyTag]);

        return services;
    }

    public static void MapApiHealthChecks(this IEndpointRouteBuilder endpoints)
    {
        // Live: the process answers. No dependency is checked, so a database outage does not restart the API.
        endpoints.MapHealthChecks("/health/live", new HealthCheckOptions
        {
            Predicate = _ => false,
            ResponseWriter = WriteJsonAsync
        }).AllowAnonymous();

        // Ready: the API can serve requests, which requires the database.
        endpoints.MapHealthChecks("/health/ready", new HealthCheckOptions
        {
            Predicate = check => check.Tags.Contains(ReadyTag),
            ResponseWriter = WriteJsonAsync
        }).AllowAnonymous();
    }

    // Only statuses are returned: these endpoints are public, so error details stay in the logs.
    private static Task WriteJsonAsync(HttpContext context, HealthReport report)
    {
        return context.Response.WriteAsJsonAsync(new
        {
            status = report.Status.ToString(),
            checks = report.Entries.ToDictionary(entry => entry.Key, entry => entry.Value.Status.ToString())
        });
    }
}
