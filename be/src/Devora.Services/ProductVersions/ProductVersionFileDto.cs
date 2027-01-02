namespace Devora.Services.ProductVersions;

public record ProductVersionFileDto(
    Guid Id,
    string FileName,
    long SizeInBytes,
    string Sha256,
    string ScanStatus,
    DateTime? ScannedAt);
