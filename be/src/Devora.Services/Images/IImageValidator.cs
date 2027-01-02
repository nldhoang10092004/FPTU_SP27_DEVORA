namespace Devora.Services.Images;

public interface IImageValidator
{
    /// <summary>
    /// Checks the size and the real file signature. The file name and the content type sent by the client
    /// are not trusted. The stream is back at its start afterwards, ready to be uploaded.
    /// </summary>
    /// <param name="content">Readable and seekable stream.</param>
    /// <param name="purpose">Decides the size limit.</param>
    /// <param name="cancellationToken">Cancels the check.</param>
    /// <exception cref="Common.BusinessException">The file is too large or not a JPEG, PNG or WebP image.</exception>
    Task<ImageFormat> ValidateAsync(Stream content, ImagePurpose purpose, CancellationToken cancellationToken);
}
