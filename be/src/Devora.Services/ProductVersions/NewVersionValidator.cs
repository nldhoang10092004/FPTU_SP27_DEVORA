namespace Devora.Services.ProductVersions;

/// <summary>Checks the files of a new version before anything is stored.</summary>
public static class NewVersionValidator
{
    public static void EnsureFilesAreValid(IReadOnlyList<NewVersionFile> files)
    {
        if (files.Count < 1 || files.Count > ProductVersionLimits.MaxFiles)
        {
            throw ProductVersionErrors.InvalidFileCount();
        }

        foreach (var file in files)
        {
            EnsureFileIsValid(file);
        }
    }

    private static void EnsureFileIsValid(NewVersionFile file)
    {
        if (file.SizeInBytes == 0)
        {
            throw ProductVersionErrors.FileEmpty();
        }

        if (file.SizeInBytes > ProductVersionLimits.MaxFileSizeInBytes)
        {
            throw ProductVersionErrors.FileTooLarge();
        }

        if (string.IsNullOrWhiteSpace(file.FileName)
            || file.FileName.Length > ProductVersionLimits.MaxFileNameLength
            || file.FileName.Any(char.IsControl))
        {
            throw ProductVersionErrors.InvalidFileName();
        }
    }
}
