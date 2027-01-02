using System.Text;
using Devora.Services.FileScanning;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Configurations;
using DotNet.Testcontainers.Containers;
using Microsoft.Extensions.Options;

namespace Devora.IntegrationTests.FileScanning;

/// <summary>Checks the real ClamAV daemon with the configuration that staging uses.</summary>
[Trait("Requires", "Docker")]
public class ClamAvScannerTests : IAsyncLifetime
{
    private const int ClamAvPort = 3310;

    private readonly IContainer container = new ContainerBuilder("clamav/clamav:1.5.5")
        .WithResourceMapping(
            FilePath.Of(Path.Combine(AppContext.BaseDirectory, "clamd.conf")),
            DirectoryPath.Of("/etc/clamav/"))
        .WithEnvironment("CLAMAV_NO_FRESHCLAMD", "true")
        .WithPortBinding(ClamAvPort, assignRandomHostPort: true)
        .WithWaitStrategy(Wait.ForUnixContainer().UntilInternalTcpPortIsAvailable(ClamAvPort))
        .Build();

    public Task InitializeAsync()
    {
        return container.StartAsync();
    }

    public async Task DisposeAsync()
    {
        await container.DisposeAsync();
    }

    [Fact]
    public async Task Clean_file_and_eicar_test_file_are_recognised()
    {
        var scanner = new ClamAvScanner(Options.Create(new ClamAvOptions
        {
            Host = container.Hostname,
            Port = container.GetMappedPublicPort(ClamAvPort)
        }));

        var isAvailable = await scanner.IsAvailableAsync(CancellationToken.None);
        var cleanVerdict = await ScanAsync(scanner, "synthetic clean file");
        var eicarVerdict = await ScanAsync(scanner, CreateEicarTestFile());

        Assert.True(isAvailable);
        Assert.False(cleanVerdict.IsInfected);
        Assert.True(eicarVerdict.IsInfected);
        Assert.Contains("eicar", eicarVerdict.Signature, StringComparison.OrdinalIgnoreCase);
    }

    private static async Task<MalwareScanVerdict> ScanAsync(ClamAvScanner scanner, string content)
    {
        using var stream = new MemoryStream(Encoding.ASCII.GetBytes(content));

        return await scanner.ScanAsync(stream, CancellationToken.None);
    }

    // The harmless industry-standard test file. It is put together here because virus scanners
    // on developer machines would delete a source file that contains the whole text.
    private static string CreateEicarTestFile()
    {
        return string.Concat(
            @"X5O!P%@AP[4\PZX54(P^)7CC)7}",
            "$EICAR-STANDARD-",
            "ANTIVIRUS-TEST-FILE!",
            "$H+H*");
    }
}
