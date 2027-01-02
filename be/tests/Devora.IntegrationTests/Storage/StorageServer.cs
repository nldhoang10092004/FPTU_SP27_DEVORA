using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;
using Devora.Services.Storage;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;
using Microsoft.Extensions.Options;

namespace Devora.IntegrationTests.Storage;

/// <summary>An S3-compatible server in a container, with the same buckets as deploy/storage/create-buckets.sh.</summary>
public class StorageServer : IAsyncLifetime
{
    private const int StoragePort = 9000;
    private const string PublicBucket = "test-public";
    private const string PrivateBucket = "test-private";

    private readonly string accessKey = Guid.NewGuid().ToString("N");
    private readonly string secretKey = Guid.NewGuid().ToString("N");
    private readonly IContainer container;

    public StorageServer()
    {
        // Same image as deploy/dev/compose.yaml.
        container = new ContainerBuilder("rustfs/rustfs:1.1.0")
            .WithEnvironment("RUSTFS_VOLUMES", "/data")
            .WithEnvironment("RUSTFS_ADDRESS", $":{StoragePort}")
            .WithEnvironment("RUSTFS_ACCESS_KEY", accessKey)
            .WithEnvironment("RUSTFS_SECRET_KEY", secretKey)
            .WithPortBinding(StoragePort, assignRandomHostPort: true)
            .WithWaitStrategy(Wait.ForUnixContainer().UntilExternalTcpPortIsAvailable(StoragePort))
            .Build();
    }

    public StorageOptions Options { get; private set; } = new();

    public S3ObjectStorage Storage { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        await container.StartAsync();

        var address = $"http://{container.Hostname}:{container.GetMappedPublicPort(StoragePort)}";
        Options = new StorageOptions
        {
            ServiceUrl = address,
            PublicEndpointUrl = address,
            AccessKey = accessKey,
            SecretKey = secretKey,
            PublicBucket = PublicBucket,
            PrivateBucket = PrivateBucket
        };
        Storage = new S3ObjectStorage(Microsoft.Extensions.Options.Options.Create(Options), TimeProvider.System);

        await CreateBucketsAsync(address);
    }

    public async Task DisposeAsync()
    {
        Storage?.Dispose();
        await container.DisposeAsync();
    }

    private async Task CreateBucketsAsync(string address)
    {
        using var client = new AmazonS3Client(
            new BasicAWSCredentials(accessKey, secretKey),
            new AmazonS3Config { ServiceURL = address, ForcePathStyle = true, AuthenticationRegion = "us-east-1" });

        await WaitUntilReadyAsync(client);
        await client.PutBucketAsync(PublicBucket);
        await client.PutBucketAsync(PrivateBucket);
        await client.PutBucketPolicyAsync(new PutBucketPolicyRequest
        {
            BucketName = PublicBucket,
            Policy = $$"""
                {
                  "Version": "2012-10-17",
                  "Statement": [{
                    "Effect": "Allow",
                    "Principal": {"AWS": ["*"]},
                    "Action": ["s3:GetObject"],
                    "Resource": ["arn:aws:s3:::{{PublicBucket}}/*"]
                  }]
                }
                """
        });
    }

    // The port opens a little earlier than the server can answer requests.
    private static async Task WaitUntilReadyAsync(AmazonS3Client client)
    {
        const int maxAttempts = 30;

        for (var attempt = 1; ; attempt++)
        {
            try
            {
                await client.ListBucketsAsync();
                return;
            }
            catch (Exception exception) when (attempt < maxAttempts && IsTemporary(exception))
            {
                await Task.Delay(TimeSpan.FromSeconds(1));
            }
        }
    }

    private static bool IsTemporary(Exception exception)
    {
        return exception is AmazonServiceException or HttpRequestException;
    }
}
