using System.Buffers.Binary;
using System.Net.Sockets;
using System.Text;
using Microsoft.Extensions.Options;

namespace Devora.Services.FileScanning;

/// <summary>
/// Sends a file to the ClamAV daemon with its INSTREAM command: each block is preceded by its length,
/// and a block of length zero ends the file. The scanner needs no access to the file storage.
/// </summary>
public class ClamAvScanner(IOptions<ClamAvOptions> options) : IMalwareScanner
{
    private const int BlockSize = 64 * 1024;
    private const int LengthPrefixSize = 4;
    private const int MaxResponseSize = 4096;

    private const string AvailableResponse = "PONG";
    private const string CleanResponse = "stream: OK";
    private const string ResponsePrefix = "stream: ";
    private const string InfectedSuffix = " FOUND";

    private static readonly TimeSpan AvailabilityTimeout = TimeSpan.FromSeconds(3);
    private static readonly byte[] PingCommand = "zPING\0"u8.ToArray();
    private static readonly byte[] StartCommand = "zINSTREAM\0"u8.ToArray();
    private static readonly byte[] EndOfFile = new byte[LengthPrefixSize];

    public string EngineName => "ClamAV";

    public async Task<MalwareScanVerdict> ScanAsync(Stream content, CancellationToken cancellationToken)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(options.Value.TimeoutSeconds));

        try
        {
            using var tcpClient = new TcpClient();
            await tcpClient.ConnectAsync(options.Value.Host, options.Value.Port, timeout.Token);
            await using var connection = tcpClient.GetStream();

            await SendFileAsync(connection, content, timeout.Token);
            var response = await ReadResponseAsync(connection, timeout.Token);

            return ParseResponse(response);
        }
        catch (Exception exception) when (exception is SocketException or IOException)
        {
            throw new MalwareScanException("The connection to ClamAV failed.", exception);
        }
        catch (OperationCanceledException exception) when (!cancellationToken.IsCancellationRequested)
        {
            throw new MalwareScanException("ClamAV did not finish in time.", exception);
        }
    }

    public async Task<bool> IsAvailableAsync(CancellationToken cancellationToken)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(AvailabilityTimeout);

        try
        {
            using var tcpClient = new TcpClient();
            await tcpClient.ConnectAsync(options.Value.Host, options.Value.Port, timeout.Token);
            await using var connection = tcpClient.GetStream();

            await connection.WriteAsync(PingCommand, timeout.Token);
            var response = await ReadResponseAsync(connection, timeout.Token);

            return response == AvailableResponse;
        }
        catch (Exception exception) when (exception is SocketException or IOException)
        {
            return false;
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return false;
        }
    }

    private static async Task SendFileAsync(Stream connection, Stream content, CancellationToken cancellationToken)
    {
        await connection.WriteAsync(StartCommand, cancellationToken);

        var block = new byte[BlockSize];
        var lengthPrefix = new byte[LengthPrefixSize];
        var bytesRead = await content.ReadAsync(block, cancellationToken);

        while (bytesRead > 0)
        {
            BinaryPrimitives.WriteInt32BigEndian(lengthPrefix, bytesRead);
            await connection.WriteAsync(lengthPrefix, cancellationToken);
            await connection.WriteAsync(block.AsMemory(0, bytesRead), cancellationToken);

            bytesRead = await content.ReadAsync(block, cancellationToken);
        }

        await connection.WriteAsync(EndOfFile, cancellationToken);
    }

    private static async Task<string> ReadResponseAsync(Stream connection, CancellationToken cancellationToken)
    {
        // ClamAV closes the connection after its answer.
        var buffer = new byte[MaxResponseSize];
        var responseLength = await connection.ReadAtLeastAsync(
            buffer,
            MaxResponseSize,
            throwOnEndOfStream: false,
            cancellationToken);

        return Encoding.UTF8.GetString(buffer, 0, responseLength).TrimEnd('\0', '\n');
    }

    // Only the two exact answers are accepted. Everything else counts as an error, never as clean.
    private static MalwareScanVerdict ParseResponse(string response)
    {
        if (response == CleanResponse)
        {
            return MalwareScanVerdict.Clean();
        }

        var isInfected = response.StartsWith(ResponsePrefix, StringComparison.Ordinal)
            && response.EndsWith(InfectedSuffix, StringComparison.Ordinal)
            && response.Length > ResponsePrefix.Length + InfectedSuffix.Length;

        if (!isInfected)
        {
            throw new MalwareScanException($"ClamAV gave an unclear answer: '{response}'.");
        }

        var signatureLength = response.Length - ResponsePrefix.Length - InfectedSuffix.Length;
        var signature = response.Substring(ResponsePrefix.Length, signatureLength);

        return MalwareScanVerdict.Infected(signature);
    }
}
