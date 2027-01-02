using System.Security.Cryptography;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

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
        builder.UseSetting("Authentication:SigningKey", CreateRandomKey());

        // Tests run background work themselves, so that they do not depend on timing.
        builder.UseSetting("BackgroundJobs:Enabled", "false");

        builder.ConfigureTestServices(services => services
            .AddControllers()
            .AddApplicationPart(typeof(RoleCheckController).Assembly));
    }

    private static string CreateRandomKey()
    {
        return Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
    }
}
