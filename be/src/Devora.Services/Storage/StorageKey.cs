namespace Devora.Services.Storage;

public static class StorageKey
{
    /// <summary>
    /// Creates a new random key such as "avatars/0f8fad5b....webp".
    /// The name that the user gave to the file is never part of the key.
    /// </summary>
    /// <param name="folder">One of <see cref="StorageFolders"/>.</param>
    /// <param name="extension">Extension chosen by the server, with the dot, or empty.</param>
    public static string Create(string folder, string extension = "")
    {
        return $"{folder}/{Guid.NewGuid():N}{extension}";
    }
}
