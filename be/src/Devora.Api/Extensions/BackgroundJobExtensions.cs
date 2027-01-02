using Devora.Api.BackgroundJobs;
using Devora.Services.FileScanning;
using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Devora.Api.Extensions;

public static class BackgroundJobExtensions
{
    private const string ForgottenFilesJobId = "reschedule-forgotten-file-scans";
    private const string MalwareScannerCheckName = "malware-scanner";
    private const string EveryTenMinutes = "*/10 * * * *";
    private static readonly TimeSpan QueuePollInterval = TimeSpan.FromSeconds(5);

    /// <summary>Registers Hangfire with PostgreSQL storage, unless "BackgroundJobs:Enabled" is false.</summary>
    public static IServiceCollection AddBackgroundJobs(this IServiceCollection services, IConfiguration configuration)
    {
        var options = GetOptions(configuration);

        if (!options.Enabled)
        {
            return services.AddSingleton<IFileScanScheduler, DisabledFileScanScheduler>();
        }

        var storageOptions = new PostgreSqlStorageOptions
        {
            SchemaName = options.SchemaName,
            QueuePollInterval = QueuePollInterval
        };

        services.AddHangfire(hangfire => hangfire
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UsePostgreSqlStorage(
                storage => storage.UseNpgsqlConnection(configuration.GetConnectionString("DevoraDb")),
                storageOptions));
        services.AddHangfireServer();
        services.AddScoped<IFileScanScheduler, HangfireFileScanScheduler>();
        services.AddHealthChecks()
            .AddCheck<MalwareScannerHealthCheck>(
                MalwareScannerCheckName,
                failureStatus: HealthStatus.Degraded,
                tags: [HealthCheckExtensions.ReadyTag]);

        return services;
    }

    /// <summary>Starts the recurring jobs. The Hangfire dashboard is not mapped, so it is not reachable at all.</summary>
    public static void UseBackgroundJobs(this WebApplication app)
    {
        if (!GetOptions(app.Configuration).Enabled)
        {
            return;
        }

        var recurringJobManager = app.Services.GetRequiredService<IRecurringJobManager>();
        recurringJobManager.AddOrUpdate<FileScanJobs>(
            ForgottenFilesJobId,
            jobs => jobs.RescheduleForgottenFilesAsync(CancellationToken.None),
            EveryTenMinutes);
    }

    private static BackgroundJobOptions GetOptions(IConfiguration configuration)
    {
        return configuration.GetSection(BackgroundJobOptions.SectionName).Get<BackgroundJobOptions>()
            ?? new BackgroundJobOptions();
    }
}
