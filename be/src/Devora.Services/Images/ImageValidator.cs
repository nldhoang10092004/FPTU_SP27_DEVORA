using Devora.Services.Common;

namespace Devora.Services.Images;

public class ImageValidator : IImageValidator
{
    private const int BytesPerMegabyte = 1024 * 1024;
    private const int AvatarLimitInMegabytes = 2;
    private const int ProductMediaLimitInMegabytes = 5;

    // A WebP file starts with "RIFF", four bytes with the file size, and "WEBP".
    private const int WebPMarkerOffset = 8;
    private const int SignatureLength = 12;

    private static readonly byte[] JpegSignature = [0xFF, 0xD8, 0xFF];
    private static readonly byte[] PngSignature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
    private static readonly byte[] RiffSignature = "RIFF"u8.ToArray();
    private static readonly byte[] WebPMarker = "WEBP"u8.ToArray();

    public async Task<ImageFormat> ValidateAsync(
        Stream content,
        ImagePurpose purpose,
        CancellationToken cancellationToken)
    {
        EnsureSizeIsAllowed(content.Length, purpose);

        var signature = new byte[SignatureLength];
        content.Position = 0;
        var signatureLength = await content.ReadAtLeastAsync(
            signature,
            SignatureLength,
            throwOnEndOfStream: false,
            cancellationToken);
        content.Position = 0;

        return DetectFormat(signature.AsSpan(0, signatureLength)) ?? throw UnsupportedFormat();
    }

    private static void EnsureSizeIsAllowed(long sizeInBytes, ImagePurpose purpose)
    {
        var limitInMegabytes = GetLimitInMegabytes(purpose);

        if (sizeInBytes > (long)limitInMegabytes * BytesPerMegabyte)
        {
            throw new BusinessException(
                BusinessErrorType.InvalidInput,
                "IMAGE_TOO_LARGE",
                $"The image must not be larger than {limitInMegabytes} MB.");
        }
    }

    private static int GetLimitInMegabytes(ImagePurpose purpose)
    {
        return purpose switch
        {
            ImagePurpose.Avatar => AvatarLimitInMegabytes,
            ImagePurpose.ProductMedia => ProductMediaLimitInMegabytes,
            _ => throw new ArgumentOutOfRangeException(nameof(purpose), purpose, "Unknown image purpose.")
        };
    }

    private static ImageFormat? DetectFormat(ReadOnlySpan<byte> signature)
    {
        if (signature.StartsWith(JpegSignature))
        {
            return ImageFormat.Jpeg;
        }

        if (signature.StartsWith(PngSignature))
        {
            return ImageFormat.Png;
        }

        var isWebP = signature.Length == SignatureLength
            && signature.StartsWith(RiffSignature)
            && signature.Slice(WebPMarkerOffset).SequenceEqual(WebPMarker);

        if (isWebP)
        {
            return ImageFormat.WebP;
        }

        return null;
    }

    private static BusinessException UnsupportedFormat()
    {
        return new BusinessException(
            BusinessErrorType.InvalidInput,
            "IMAGE_FORMAT_NOT_SUPPORTED",
            "Only JPEG, PNG and WebP images are accepted.");
    }
}
