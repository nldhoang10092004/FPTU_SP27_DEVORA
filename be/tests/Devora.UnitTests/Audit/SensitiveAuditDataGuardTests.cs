using System.Text.Json;
using Devora.Services.Audit;

namespace Devora.UnitTests.Audit;

public class SensitiveAuditDataGuardTests
{
    [Theory]
    [InlineData("""{"password":"x"}""")]
    [InlineData("""{"newPassword":"x"}""")]
    [InlineData("""{"refresh_token":"x"}""")]
    [InlineData("""{"otp":"123456"}""")]
    [InlineData("""{"otpCode":"123456"}""")]
    [InlineData("""{"emailOtp":"123456"}""")]
    [InlineData("""{"emailOTPCode":"123456"}""")]
    [InlineData("""{"OTPValue":"123456"}""")]
    [InlineData("""{"emailotp":"123456"}""")]
    [InlineData("""{"emailotpcode":"123456"}""")]
    [InlineData("""{"request":{"items":[{"EMAILOTPCODE":"123456"}]}}""")]
    [InlineData("""{"otp2":"123456"}""")]
    [InlineData("""{"request":{"items":[{"reset_otp":"123456"}]}}""")]
    [InlineData("""{"id_number":"x"}""")]
    [InlineData("""{"request":{"items":[{"accessToken":"x"}]}}""")]
    public void Sensitive_fields_are_rejected_at_any_depth(string json)
    {
        var node = JsonSerializer.SerializeToNode(JsonDocument.Parse(json));

        Assert.Throws<ArgumentException>(() => SensitiveAuditDataGuard.EnsureNoSensitiveFields(node));
    }

    [Theory]
    [InlineData("""{"reason":"Spam","previousStatus":"ACTIVE"}""")]
    [InlineData("""{"footprint":1}""")]
    [InlineData("""{"carbonFootprint":1}""")]
    [InlineData("null")]
    public void Other_fields_are_allowed(string json)
    {
        var node = JsonSerializer.SerializeToNode(JsonDocument.Parse(json));

        SensitiveAuditDataGuard.EnsureNoSensitiveFields(node);
    }
}
