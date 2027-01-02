using Npgsql;
using Testcontainers.PostgreSql;

namespace Devora.IntegrationTests.Infrastructure;

/// <summary>
/// A clean PostgreSQL database for the tests, created from docs/db/schema.sql in a container.
/// Without Docker, set DEVORA_TEST_DB to a local database where schema.sql is already applied.
/// </summary>
public class PostgresDatabase : IAsyncLifetime
{
    private const string LocalDatabaseVariable = "DEVORA_TEST_DB";

    // Same major version as the shared development database.
    private const string ImageName = "pgvector/pgvector:pg17";

    private const string SearchPath = "devora,public";

    private const string CreateSchemaSql = """
        CREATE EXTENSION vector SCHEMA public;
        CREATE EXTENSION citext SCHEMA public;
        CREATE EXTENSION pg_trgm SCHEMA public;
        CREATE EXTENSION unaccent SCHEMA public;
        CREATE EXTENSION pgcrypto SCHEMA public;
        CREATE SCHEMA devora;
        """;

    private PostgreSqlContainer? container;

    public string ConnectionString { get; private set; } = string.Empty;

    public async Task InitializeAsync()
    {
        var localConnectionString = Environment.GetEnvironmentVariable(LocalDatabaseVariable);

        if (string.IsNullOrWhiteSpace(localConnectionString))
        {
            ConnectionString = await StartContainerAsync();
        }
        else
        {
            EnsureDatabaseIsLocal(localConnectionString);
            ConnectionString = WithSearchPath(localConnectionString);
        }
    }

    public async Task DisposeAsync()
    {
        if (container is not null)
        {
            await container.DisposeAsync();
        }
    }

    private async Task<string> StartContainerAsync()
    {
        container = new PostgreSqlBuilder(ImageName).Build();
        await container.StartAsync();

        var connectionString = WithSearchPath(container.GetConnectionString());
        var schemaFile = Path.Combine(AppContext.BaseDirectory, "schema.sql");

        await ExecuteSqlAsync(connectionString, CreateSchemaSql);
        await ExecuteSqlAsync(connectionString, await File.ReadAllTextAsync(schemaFile));

        return connectionString;
    }

    private static string WithSearchPath(string connectionString)
    {
        var connectionStringBuilder = new NpgsqlConnectionStringBuilder(connectionString)
        {
            SearchPath = SearchPath
        };

        return connectionStringBuilder.ConnectionString;
    }

    private static async Task ExecuteSqlAsync(string connectionString, string sql)
    {
        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync();

        await using var command = new NpgsqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync();
    }

    // The tests write data, so they must never run against the shared database.
    private static void EnsureDatabaseIsLocal(string connectionString)
    {
        var host = new NpgsqlConnectionStringBuilder(connectionString).Host;

        if (host != "localhost" && host != "127.0.0.1")
        {
            throw new InvalidOperationException($"{LocalDatabaseVariable} must point to a local database.");
        }
    }
}
