namespace Devora.Services.ProductVersions;

public record NewVersion(string VersionLabel, string? Changelog, IReadOnlyList<NewVersionFile> Files);
