namespace Devora.Services.Security;

/// <summary>Encrypts single database fields such as IP addresses and identity data (columns ending in "_enc").</summary>
public interface IFieldEncryptor
{
    byte[] Encrypt(string plainText);

    /// <exception cref="System.Security.Cryptography.CryptographicException">
    /// The value was changed, or it was encrypted with a different key.
    /// </exception>
    string Decrypt(byte[] encryptedValue);
}
