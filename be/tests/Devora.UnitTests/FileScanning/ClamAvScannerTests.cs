using System.Buffers.Binary;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Devora.Services.FileScanning;
using Microsoft.Extensions.Options;

namespace Devora.UnitTests.FileScanning;

public class ClamAvScannerTests
{
    [Fact]
    public async Task Whole_file_is_sent_and_a_clean_answer_is_accepted()
    {
        var content = new byte[200_000];
        Random.Shared.NextBytes(content);
        using var server = new FakeClamAvServer("stream: OK\0");

        var verdict = await ScanAsync(server.Port, content);

        Assert.False(verdict.IsInfected);
        Assert.Equal(content, await server.ReceivedContent);
    }

    [Fact]
    public async Task Signature_of_an_infected_file_is_returned()
    {
        using var server = new FakeClamAvServer("stream: Synthetic.Test-1 FOUND\0");

        var verdict = await ScanAsync(server.Port, [1, 2, 3]);

        Assert.True(verdict.IsInfected);
        Assert.Equal("Synthetic.Test-1", verdict.Signature);
    }

    [Theory]
    [InlineData("")]
    [InlineData("stream: O")]
    [InlineData("stream: OK but something else\0")]
    [InlineData("stream:  FOUND\0")]
    [InlineData("INSTREAM size limit exceeded. ERROR\0")]
    public async Task Unclear_answer_is_an_error_and_never_clean(string response)
    {
        using var server = new FakeClamAvServer(response);

        await Assert.ThrowsAsync<MalwareScanException>(() => ScanAsync(server.Port, [1, 2, 3]));
    }

    [Fact]
    public async Task Offline_scanner_is_an_error()
    {
        int unusedPort;

        using (var server = new FakeClamAvServer("stream: OK\0"))
        {
            unusedPort = server.Port;
        }

        await Assert.ThrowsAsync<MalwareScanException>(() => ScanAsync(unusedPort, [1, 2, 3]));
        Assert.False(await CreateScanner(unusedPort, timeoutSeconds: 30).IsAvailableAsync(CancellationToken.None));
    }

    [Fact]
    public async Task Scanner_that_does_not_answer_in_time_is_an_error()
    {
        using var silentServer = new TcpListener(IPAddress.Loopback, port: 0);
        silentServer.Start();
        var port = ((IPEndPoint)silentServer.LocalEndpoint).Port;

        await Assert.ThrowsAsync<MalwareScanException>(() => ScanAsync(port, [1, 2, 3], timeoutSeconds: 1));
    }

    private static Task<MalwareScanVerdict> ScanAsync(int port, byte[] content, int timeoutSeconds = 30)
    {
        return CreateScanner(port, timeoutSeconds).ScanAsync(new MemoryStream(content), CancellationToken.None);
    }

    private static ClamAvScanner CreateScanner(int port, int timeoutSeconds)
    {
        return new ClamAvScanner(Options.Create(new ClamAvOptions
        {
            Host = "127.0.0.1",
            Port = port,
            TimeoutSeconds = timeoutSeconds
        }));
    }

    /// <summary>Speaks the INSTREAM protocol for one connection and gives a fixed answer.</summary>
    private sealed class FakeClamAvServer : IDisposable
    {
        private readonly TcpListener listener = new(IPAddress.Loopback, port: 0);

        public FakeClamAvServer(string response)
        {
            listener.Start();
            Port = ((IPEndPoint)listener.LocalEndpoint).Port;
            ReceivedContent = AnswerOneConnectionAsync(response);
        }

        public int Port { get; }

        public Task<byte[]> ReceivedContent { get; }

        public void Dispose()
        {
            listener.Dispose();
        }

        private async Task<byte[]> AnswerOneConnectionAsync(string response)
        {
            using var client = await listener.AcceptTcpClientAsync();
            await using var connection = client.GetStream();

            var command = new byte["zINSTREAM\0".Length];
            await connection.ReadExactlyAsync(command);
            Assert.Equal("zINSTREAM\0", Encoding.ASCII.GetString(command));

            using var receivedContent = new MemoryStream();
            var blockLength = await ReadBlockLengthAsync(connection);

            while (blockLength > 0)
            {
                var block = new byte[blockLength];
                await connection.ReadExactlyAsync(block);
                receivedContent.Write(block);
                blockLength = await ReadBlockLengthAsync(connection);
            }

            await connection.WriteAsync(Encoding.ASCII.GetBytes(response));

            return receivedContent.ToArray();
        }

        private static async Task<int> ReadBlockLengthAsync(Stream connection)
        {
            var lengthPrefix = new byte[4];
            await connection.ReadExactlyAsync(lengthPrefix);

            return BinaryPrimitives.ReadInt32BigEndian(lengthPrefix);
        }
    }
}
