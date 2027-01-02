using System.Text;
using Devora.Services.Common;
using Devora.Services.Images;

namespace Devora.UnitTests.Images;

public class ImageValidatorTests
{
    private const int BytesPerMegabyte = 1024 * 1024;

    private static readonly byte[] PngHeader = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0, 0, 0, 0];
    private static readonly byte[] JpegHeader = [0xFF, 0xD8, 0xFF, 0xE0, 0, 0, 0, 0, 0, 0, 0, 0];
    private static readonly byte[] WebPHeader = "RIFF\0\0\0\0WEBP"u8.ToArray();

    private readonly ImageValidator imageValidator = new();

    public static TheoryData<byte[], string> AcceptedImages => new()
    {
        { PngHeader, "image/png" },
        { JpegHeader, "image/jpeg" },
        { WebPHeader, "image/webp" }
    };

    [Theory]
    [MemberData(nameof(AcceptedImages))]
    public async Task Format_is_detected_from_the_content(byte[] content, string expectedContentType)
    {
        using var stream = new MemoryStream(content);

        var format = await ValidateAsync(stream, ImagePurpose.Avatar);

        Assert.Equal(expectedContentType, format.ContentType);
        Assert.Equal(0, stream.Position);
    }

    [Theory]
    [InlineData("<svg onload=alert(1)></svg>")]
    [InlineData("GIF89a______")]
    [InlineData("RIFF\0\0\0\0WAVE")]
    [InlineData("MZ")]
    [InlineData("")]
    public async Task File_that_is_not_an_accepted_image_is_rejected(string content)
    {
        using var stream = new MemoryStream(Encoding.Latin1.GetBytes(content));

        var exception = await Assert.ThrowsAsync<BusinessException>(
            () => ValidateAsync(stream, ImagePurpose.ProductMedia));

        Assert.Equal("IMAGE_FORMAT_NOT_SUPPORTED", exception.Code);
    }

    [Theory]
    [InlineData(ImagePurpose.Avatar, 2)]
    [InlineData(ImagePurpose.ProductMedia, 5)]
    public async Task Size_limit_depends_on_the_purpose(ImagePurpose purpose, int limitInMegabytes)
    {
        using var largestAllowedImage = CreatePng(limitInMegabytes * BytesPerMegabyte);
        using var tooLargeImage = CreatePng(limitInMegabytes * BytesPerMegabyte + 1);

        await ValidateAsync(largestAllowedImage, purpose);
        var exception = await Assert.ThrowsAsync<BusinessException>(() => ValidateAsync(tooLargeImage, purpose));

        Assert.Equal("IMAGE_TOO_LARGE", exception.Code);
    }

    private Task<ImageFormat> ValidateAsync(Stream content, ImagePurpose purpose)
    {
        return imageValidator.ValidateAsync(content, purpose, CancellationToken.None);
    }

    private static MemoryStream CreatePng(int sizeInBytes)
    {
        var content = new byte[sizeInBytes];
        PngHeader.CopyTo(content, 0);

        return new MemoryStream(content);
    }
}
