using Devora.Services.Authentication;

namespace Devora.UnitTests.Authentication;

public class AuthenticationOptionsValidatorTests
{
    private readonly AuthenticationOptionsValidator validator = new();

    [Fact]
    public void Default_limits_are_valid()
    {
        Assert.True(validator.Validate(name: null, CreateOptions()).Succeeded);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Every_limit_must_be_positive(int value)
    {
        var options = CreateOptions();
        options.AccessTokenMinutes = value;
        options.RefreshTokenDays = value;
        options.MaxFailedSignIns = value;
        options.LockoutMinutes = value;

        var result = validator.Validate(name: null, options);

        Assert.Equal(4, result.Failures?.Count());
    }

    [Fact]
    public void Short_signing_key_is_rejected()
    {
        var options = CreateOptions();
        options.SigningKey = new string('x', 31);

        Assert.True(validator.Validate(name: null, options).Failed);
    }

    private static AuthenticationOptions CreateOptions()
    {
        return new AuthenticationOptions { SigningKey = new string('x', 32) };
    }
}
