using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;

namespace Devora.Services.Security;

/// <summary>
/// AES-256-GCM encryption. Stored layout: format version (1 byte), nonce (12 bytes), tag (16 bytes), cipher text.
/// A new random nonce is used for every value, so equal inputs give different outputs.
/// </summary>
public class AesGcmFieldEncryptor(IOptions<FieldEncryptionOptions> options) : IFieldEncryptor
{
    private const byte FormatVersion = 1;
    private const int VersionSize = 1;
    private const int NonceSize = 12;
    private const int TagSize = 16;
    private const int HeaderSize = VersionSize + NonceSize + TagSize;

    private readonly byte[] key = Convert.FromBase64String(options.Value.Key);

    public byte[] Encrypt(string plainText)
    {
        ArgumentNullException.ThrowIfNull(plainText);

        var plainBytes = Encoding.UTF8.GetBytes(plainText);
        var nonce = RandomNumberGenerator.GetBytes(NonceSize);
        var tag = new byte[TagSize];
        var cipherText = new byte[plainBytes.Length];

        using var aesGcm = new AesGcm(key, TagSize);
        aesGcm.Encrypt(nonce, plainBytes, cipherText, tag);

        var encryptedValue = new byte[HeaderSize + cipherText.Length];
        encryptedValue[0] = FormatVersion;
        nonce.CopyTo(encryptedValue, VersionSize);
        tag.CopyTo(encryptedValue, VersionSize + NonceSize);
        cipherText.CopyTo(encryptedValue, HeaderSize);

        return encryptedValue;
    }

    public string Decrypt(byte[] encryptedValue)
    {
        ArgumentNullException.ThrowIfNull(encryptedValue);

        if (encryptedValue.Length < HeaderSize || encryptedValue[0] != FormatVersion)
        {
            throw new CryptographicException("The encrypted value has an unknown format.");
        }

        var nonce = encryptedValue.AsSpan(VersionSize, NonceSize);
        var tag = encryptedValue.AsSpan(VersionSize + NonceSize, TagSize);
        var cipherText = encryptedValue.AsSpan(HeaderSize);
        var plainBytes = new byte[cipherText.Length];

        using var aesGcm = new AesGcm(key, TagSize);
        aesGcm.Decrypt(nonce, cipherText, tag, plainBytes);

        return Encoding.UTF8.GetString(plainBytes);
    }
}
