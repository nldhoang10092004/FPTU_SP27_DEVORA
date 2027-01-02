using System.ComponentModel.DataAnnotations;
using Devora.Services.ProductVersions;

namespace Devora.Api.Contracts;

/// <summary>Multipart form of UC-028.</summary>
public class UploadVersionForm
{
    [Required]
    [RegularExpression(ProductVersionLimits.LabelPattern)]
    public string VersionLabel { get; set; } = string.Empty;

    [MaxLength(ProductVersionLimits.MaxChangelogLength)]
    public string? Changelog { get; set; }

    [Required]
    public List<IFormFile> Files { get; set; } = [];

    public NewVersion ToNewVersion()
    {
        var files = Files
            .Select(file => new NewVersionFile(GetNameWithoutPath(file.FileName), file.Length, file.OpenReadStream))
            .ToList();

        return new NewVersion(VersionLabel, Changelog, files);
    }

    // Some clients send a full path. Both separators are handled, whatever system the server runs on.
    private static string GetNameWithoutPath(string fileName)
    {
        var lastSeparatorIndex = fileName.LastIndexOfAny(['/', '\\']);

        return fileName.Substring(lastSeparatorIndex + 1);
    }
}
