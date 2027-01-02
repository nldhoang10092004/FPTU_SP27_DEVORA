namespace Devora.Api.BackgroundJobs;

public class BackgroundJobOptions
{
    public const string SectionName = "BackgroundJobs";

    /// <summary>Off in Development by default, because Hangfire needs its own database schema.</summary>
    public bool Enabled { get; set; }

    /// <summary>Schema for the Hangfire tables. Developers on the shared database must not share one schema.</summary>
    public string SchemaName { get; set; } = "hangfire";
}
