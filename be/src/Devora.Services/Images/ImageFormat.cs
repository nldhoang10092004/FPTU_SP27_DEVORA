namespace Devora.Services.Images;

/// <summary>An accepted image format, with the content type and extension that the server assigns.</summary>
public record ImageFormat(string ContentType, string Extension)
{
    public static readonly ImageFormat Jpeg = new("image/jpeg", ".jpg");
    public static readonly ImageFormat Png = new("image/png", ".png");
    public static readonly ImageFormat WebP = new("image/webp", ".webp");
}
