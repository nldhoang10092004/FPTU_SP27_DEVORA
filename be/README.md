# DEVORA back-end

ASP.NET Core 10 · EF Core 10 · PostgreSQL + pgvector

## Run locally

Requires the .NET 10 SDK or newer.

```powershell
# Once: store your own connection string outside the repository
dotnet user-secrets set "ConnectionStrings:DevoraDb" "Host=<host>;Port=5432;Database=devora;Username=<user>;Password=<password>;SSL Mode=Require" --project be/src/Devora.Api

# Once: create your own random keys (32 bytes, Base64) for encrypted database fields and for access tokens
foreach ($name in "FieldEncryption:Key", "Authentication:SigningKey") {
    $bytes = New-Object byte[] 32
    [Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes)
    dotnet user-secrets set $name ([Convert]::ToBase64String($bytes)) --project be/src/Devora.Api
}

dotnet run --project be/src/Devora.Api --launch-profile http
```

The API does not start without these two keys. Data encrypted with one key cannot be read with another key, so keep the key of a shared environment in a safe place.

The API listens on `http://localhost:5273`:

| Endpoint | Purpose |
|---|---|
| `GET /health/live` | The process is running (does not check the database) |
| `GET /health/ready` | The API can reach the database (503 if it cannot). Storage and scanner outages report `Degraded` (200). With background jobs on, it also shows the malware scanner (`Degraded`, still 200, if it is offline) |
| `POST /api/auth/sign-in`, `/refresh`, `/sign-out`, `/sign-out-all` | Sessions: JWT access token (15 minutes) and rotating refresh token (30 days) |
| `GET`, `POST /api/seller/products/{productId}/versions` | Upload a product version (multipart form) and read the scan status |
| `GET /api/categories` | Sample vertical slice |
| `GET /openapi/v1.json` | OpenAPI document (Development only) |

## Test

```powershell
dotnet test be/tests/Devora.UnitTests
dotnet test be/tests/Devora.IntegrationTests
```

The integration tests run the real API against a clean PostgreSQL container that is created from `docs/db/schema.sql`, so they need Docker. Without Docker, set `DEVORA_TEST_DB` to the connection string of a **local** database where `schema.sql` is already applied. Never use the shared database.

Tests marked `Requires=Docker` always start a container. To leave them out: `dotnet test be/tests/Devora.IntegrationTests --filter "Requires!=Docker"`.

## File storage

Features that store files need an S3-compatible server. For development it runs in Docker:

```powershell
# Once: copy the example, then choose your own access key and secret key in deploy/dev/.env
Copy-Item deploy/dev/.env.example deploy/dev/.env

docker compose --env-file deploy/dev/.env -f deploy/dev/compose.yaml up -d

# Once: give the same two values to the API
dotnet user-secrets set "Storage:AccessKey" "<access key>" --project be/src/Devora.Api
dotnet user-secrets set "Storage:SecretKey" "<secret key>" --project be/src/Devora.Api
```

- The **public** area holds covers, gallery images and avatars. The **private** area holds deliverables and identity documents.
- Check an image with `IImageValidator` first, create the key with `StorageKey.Create(...)`, then upload through `IObjectStorage`. Never use the file name of the user as a path.
- The API starts without these settings; the first use of the storage fails if they are missing.

## Background jobs and malware scans

Uploaded deliverables are scanned by ClamAV in a Hangfire job. Jobs are **off** on developer machines by default: uploads work, but files stay `PENDING`. To turn them on:

1. Start ClamAV with the compose file above.
2. Use your own Hangfire schema, created once by the database owner with `docs/db/hangfire-schemas.sql`:

```powershell
dotnet user-secrets set "BackgroundJobs:Enabled" "true" --project be/src/Devora.Api
dotnet user-secrets set "BackgroundJobs:SchemaName" "hangfire_<your name>" --project be/src/Devora.Api
```

- Only a clear "clean" answer makes a file `CLEAN`. If the scanner is offline or unclear, the scan is repeated after 1, 2, 4, 8 and 16 minutes; then the file gets the status `ERROR` and stays blocked.
- A job can run more than once. Write every job so that a repeated run changes nothing. When a job must follow a database change, queue it before the commit and let it check the saved state under the row lock.
- The Hangfire dashboard is not mapped, so it is not reachable.

## Layers

```
Devora.Api  →  Devora.Services  →  Devora.Repositories  →  Devora.Data
controllers    business rules      queries                 DbContext, entities
```

1. Controllers call **only** services. They never use a repository or `DevoraDbContext`.
2. Services call repositories. They never use `DevoraDbContext`.
3. Only repositories use `DevoraDbContext`. The one exception is `Devora.Api` start-up code, which registers it and its health check.
4. Controllers never return EF entities. They return DTOs (records) defined in `Devora.Services`.
5. Depend on interfaces (`ICategoryService`, `ICategoryRepository`), so that each layer can be tested on its own.

## Add a feature

Copy the `Categories` slice; each layer has one folder per feature:

1. `Devora.Repositories/<Feature>/`: repository interface and class, registered in `Devora.Repositories/DependencyInjection.cs`.
2. `Devora.Services/<Feature>/`: DTOs, service interface and class, registered in `Devora.Services/DependencyInjection.cs`.
3. `Devora.Api/Controllers/`: controller.

## Conventions

- **Database first:** `docs/db/schema.sql` is the source of truth. `Devora.Data/Entities` and `DevoraDbContext.cs` are generated by `be/scripts/scaffold-db.ps1`; never edit them by hand. Additions go in `Devora.Data/Extensions`. No EF Core migrations, no `EnsureCreated()`.
- **Saving:** repositories only add or change entities. The service saves through `IUnitOfWork`, and opens a transaction when it locks rows or saves more than once.
- **Audit:** call `IAuditWriter.Write(...)` **before** saving, so that the event is stored in the same transaction as the business change.
- **Encrypted fields:** columns ending in `_enc` are written and read with `IFieldEncryptor`.
- **Authorization:** protect endpoints with `[Authorize(Policy = AuthorizationPolicies.Seller)]` (or `Buyer`, `Admin`). Read the user from `ICurrentUser`, never from request data, and check in the service that the record belongs to that user.
- **Sessions:** create and revoke sessions only through `ISessionManager`. Lock rows in the order user, session, refresh token. Roles are compared with the database on every request: after a role change the old access token gets 401, and the client refreshes it.
- **Expected errors:** throw a `BusinessException` with a stable code. The API returns it as ProblemDetails with `code`, and the clients translate the code.
- **Errors:** let unexpected exceptions propagate. The API returns ProblemDetails with a `traceId`; use it to find the full error in the logs.
- **Logging:** inject `ILogger<T>` and use message templates (`"Order {OrderId} created"`). Never log connection strings, tokens or passwords.
- **CORS:** allowed web origins are in `Cors:AllowedOrigins`.
- **Secrets:** never in `appsettings*.json`. Use user-secrets locally and environment variables on servers (`ConnectionStrings__DevoraDb`).
