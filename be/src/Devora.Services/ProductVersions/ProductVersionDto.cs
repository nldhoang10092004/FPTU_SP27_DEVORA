namespace Devora.Services.ProductVersions;

public record ProductVersionDto(
    Guid Id,
    string VersionLabel,
    string? Changelog,
    string Status,
    DateTime CreatedAt,
    IReadOnlyList<ProductVersionFileDto> Files);
