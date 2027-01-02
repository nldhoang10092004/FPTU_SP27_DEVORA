using System.Security.Cryptography;
using Devora.Services.Security;
using Microsoft.Extensions.Options;

namespace Devora.UnitTests.Security;

public class AesGcmFieldEncryptorTests
{
    private readonly AesGcmFieldEncryptor encryptor = CreateEncryptor(RandomNumberGenerator.GetBytes(32));

    [Theory]
    [InlineData("203.0.113.10")]
    [InlineData("Nguyễn Văn Á")]
    [InlineData("")]
    public void Decrypt_returns_the_original_text(string plainText)
    {
        var encryptedValue = encryptor.Encrypt(plainText);

        Assert.Equal(plainText, encryptor.Decrypt(encryptedValue));
    }

    [Fact]
    public void Encrypt_gives_a_different_value_each_time()
    {
        var firstValue = encryptor.Encrypt("203.0.113.10");
        var secondValue = encryptor.Encrypt("203.0.113.10");

        Assert.NotEqual(firstValue, secondValue);
    }

    [Fact]
    public void Decrypt_rejects_a_changed_value()
    {
        var encryptedValue = encryptor.Encrypt("203.0.113.10");
        encryptedValue[^1] ^= 1;

        Assert.ThrowsAny<CryptographicException>(() => encryptor.Decrypt(encryptedValue));
    }

    [Fact]
    public void Decrypt_rejects_a_value_encrypted_with_another_key()
    {
        var otherEncryptor = CreateEncryptor(RandomNumberGenerator.GetBytes(32));
        var encryptedValue = otherEncryptor.Encrypt("203.0.113.10");

        Assert.ThrowsAny<CryptographicException>(() => encryptor.Decrypt(encryptedValue));
    }

    [Fact]
    public void Decrypt_rejects_an_unknown_format()
    {
        Assert.Throws<CryptographicException>(() => encryptor.Decrypt([1, 2, 3]));
    }

    [Theory]
    [InlineData("")]
    [InlineData("not base64")]
    [InlineData("c2hvcnQ=")]
    public void Validator_rejects_a_missing_or_wrong_key(string key)
    {
        var result = new FieldEncryptionOptionsValidator().Validate(null, new FieldEncryptionOptions { Key = key });

        Assert.True(result.Failed);
    }

    [Theory]
    [InlineData(32, true)]
    [InlineData(31, false)]
    [InlineData(64, false)]
    public void Validator_accepts_only_a_256_bit_key(int keySizeInBytes, bool expectedToSucceed)
    {
        var key = Convert.ToBase64String(new byte[keySizeInBytes]);

        var result = new FieldEncryptionOptionsValidator().Validate(null, new FieldEncryptionOptions { Key = key });

        Assert.Equal(expectedToSucceed, result.Succeeded);
    }

    private static AesGcmFieldEncryptor CreateEncryptor(byte[] key)
    {
        return new AesGcmFieldEncryptor(Options.Create(new FieldEncryptionOptions
        {
            Key = Convert.ToBase64String(key)
        }));
    }
}
