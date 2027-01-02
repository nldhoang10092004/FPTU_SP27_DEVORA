using Devora.Services.FileScanning;

namespace Devora.UnitTests.FileScanning;

public class FileScanRetryPolicyTests
{
    [Theory]
    [InlineData(1, 1)]
    [InlineData(2, 2)]
    [InlineData(3, 4)]
    [InlineData(4, 8)]
    [InlineData(5, 16)]
    public void Delay_doubles_after_each_failure(int failedScans, int expectedMinutes)
    {
        var delay = FileScanRetryPolicy.GetDelayBeforeNextTry(failedScans);

        Assert.Equal(TimeSpan.FromMinutes(expectedMinutes), delay);
    }

    [Fact]
    public void There_is_no_try_after_the_fifth_retry()
    {
        Assert.Null(FileScanRetryPolicy.GetDelayBeforeNextTry(failedScans: 6));
    }
}
