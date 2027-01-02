namespace Devora.Services.FileScanning;

/// <summary>After a failed scan: 5 more tries, after 1, 2, 4, 8 and 16 minutes (UC-045, EX-2).</summary>
public static class FileScanRetryPolicy
{
    public const int MaxRetries = 5;

    /// <param name="failedScans">Number of failed scans of the file so far, at least 1.</param>
    /// <returns>How long to wait before the next try, or null when there are no tries left.</returns>
    public static TimeSpan? GetDelayBeforeNextTry(int failedScans)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(failedScans, 1);

        if (failedScans > MaxRetries)
        {
            return null;
        }

        return TimeSpan.FromMinutes(Math.Pow(2, failedScans - 1));
    }
}
