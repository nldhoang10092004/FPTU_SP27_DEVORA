using System.Net.Http.Headers;
using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.Extensions.Options;

namespace Devora.Services.Storage;

/// <summary>Object storage on any S3-compatible server.</summary>
public sealed class S3ObjectStorage : IObjectStorage, IDisposable
{
    private readonly StorageOptions storageOptions;
    private readonly TimeProvider timeProvider;
    private readonly AmazonS3Client storageClient;

    // A presigned URL is valid only for the host it was signed for, so links need a client with the public address.
    private readonly AmazonS3Client linkClient;

    public S3ObjectStorage(IOptions<StorageOptions> options, TimeProvider timeProvider)
    {
        storageOptions = options.Value;
        this.timeProvider = timeProvider;
        storageClient = CreateClient(storageOptions.ServiceUrl);
        linkClient = CreateClient(storageOptions.PublicEndpointUrl);
    }

    public async Task CheckPrivateBucketAsync(CancellationToken cancellationToken)
    {
        var request = new HeadBucketRequest { BucketName = storageOptions.PrivateBucket };
        await storageClient.HeadBucketAsync(request, cancellationToken);
    }

    public async Task UploadAsync(
        StorageArea area,
        string key,
        Stream content,
        string contentType,
        CancellationToken cancellationToken)
    {
        var request = new PutObjectRequest
        {
            BucketName = GetBucketName(area),
            Key = key,
            InputStream = content,
            ContentType = contentType,
            AutoCloseStream = false
        };

        await storageClient.PutObjectAsync(request, cancellationToken);
    }

    public async Task<Stream> OpenReadAsync(StorageArea area, string key, CancellationToken cancellationToken)
    {
        var response = await storageClient.GetObjectAsync(GetBucketName(area), key, cancellationToken);

        return response.ResponseStream;
    }

    public async Task CopyAsync(
        StorageArea area,
        string sourceKey,
        string destinationKey,
        CancellationToken cancellationToken)
    {
        var bucketName = GetBucketName(area);

        await storageClient.CopyObjectAsync(bucketName, sourceKey, bucketName, destinationKey, cancellationToken);
    }

    public async Task DeleteAsync(StorageArea area, string key, CancellationToken cancellationToken)
    {
        await storageClient.DeleteObjectAsync(GetBucketName(area), key, cancellationToken);
    }

    public Uri CreatePresignedDownloadUrl(string key, string downloadFileName, TimeSpan lifetime)
    {
        // "attachment" makes the browser save the file instead of opening it.
        var contentDisposition = new ContentDispositionHeaderValue("attachment")
        {
            FileNameStar = downloadFileName
        };
        var request = new GetPreSignedUrlRequest
        {
            BucketName = storageOptions.PrivateBucket,
            Key = key,
            Verb = HttpVerb.GET,
            Expires = timeProvider.GetUtcNow().UtcDateTime.Add(lifetime),
            Protocol = GetProtocol(storageOptions.PublicEndpointUrl)
        };
        request.ResponseHeaderOverrides.ContentDisposition = contentDisposition.ToString();

        // Without this, a browser or proxy could keep a private file after the link has expired.
        request.ResponseHeaderOverrides.CacheControl = "no-store";

        return new Uri(linkClient.GetPreSignedURL(request));
    }

    public Uri GetPublicUrl(string key)
    {
        var endpoint = storageOptions.PublicEndpointUrl.TrimEnd('/');

        return new Uri($"{endpoint}/{storageOptions.PublicBucket}/{key}");
    }

    public void Dispose()
    {
        storageClient.Dispose();
        linkClient.Dispose();
    }

    private string GetBucketName(StorageArea area)
    {
        return area switch
        {
            StorageArea.Public => storageOptions.PublicBucket,
            StorageArea.Private => storageOptions.PrivateBucket,
            _ => throw new ArgumentOutOfRangeException(nameof(area), area, "Unknown storage area.")
        };
    }

    private AmazonS3Client CreateClient(string serviceUrl)
    {
        var credentials = new BasicAWSCredentials(storageOptions.AccessKey, storageOptions.SecretKey);
        var configuration = new AmazonS3Config
        {
            ServiceURL = serviceUrl,
            AuthenticationRegion = storageOptions.Region,
            ForcePathStyle = true,

            // The newer AWS checksum headers are not supported by every S3-compatible server.
            RequestChecksumCalculation = RequestChecksumCalculation.WHEN_REQUIRED,
            ResponseChecksumValidation = ResponseChecksumValidation.WHEN_REQUIRED
        };

        return new AmazonS3Client(credentials, configuration);
    }

    private static Protocol GetProtocol(string address)
    {
        if (new Uri(address).Scheme == Uri.UriSchemeHttp)
        {
            return Protocol.HTTP;
        }

        return Protocol.HTTPS;
    }
}
