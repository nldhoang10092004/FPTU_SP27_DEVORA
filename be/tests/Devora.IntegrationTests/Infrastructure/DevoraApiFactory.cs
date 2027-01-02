using System.Security.Cryptography;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Devora.IntegrationTests.Infrastructure;

/// <summary>Runs the real API in memory against the test database.</summary>
public class DevoraApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgresDatabase database = new();

    public Task InitializeAsync()
    {
        return database.InitializeAsync();
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await base.DisposeAsync();
        await database.DisposeAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Not "Development": personal user-secrets must not reach the tests.
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:DevoraDb", database.ConnectionString);
        builder.UseSetting("FieldEncryption:Key", CreateRandomKey());
    }

    private static string CreateRandomKey()
    {
        return Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
    }
}
