namespace Devora.Services.FileScanning;

/// <summary>Values allowed by ck_stored_files_scan. Only CLEAN files can be published or downloaded.</summary>
public static class FileScanStatuses
{
    public const string Pending = "PENDING";
    public const string Clean = "CLEAN";
    public const string Infected = "INFECTED";

    /// <summary>The scan failed for good after every retry. Such a file is never treated as clean.</summary>
    public const string Error = "ERROR";
}
