namespace Devora.Services.ProductVersions;

/// <summary>One uploaded file.</summary>
/// <param name="FileName">Name on the seller's computer. Shown to users, never used as a storage path.</param>
/// <param name="SizeInBytes">Size of the content.</param>
/// <param name="OpenContent">Opens a new seekable stream. The service closes it.</param>
public record NewVersionFile(string FileName, long SizeInBytes, Func<Stream> OpenContent);
