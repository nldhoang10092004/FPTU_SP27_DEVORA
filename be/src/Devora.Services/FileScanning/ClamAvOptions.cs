namespace Devora.Services.FileScanning;

public class ClamAvOptions
{
    public const string SectionName = "ClamAv";

    public string Host { get; set; } = "localhost";

    public int Port { get; set; } = 3310;

    /// <summary>Longest time for one file, including sending it to the scanner.</summary>
    public int TimeoutSeconds { get; set; } = 900;
}
