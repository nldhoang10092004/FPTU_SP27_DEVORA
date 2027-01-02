# DEVORA staging

## Server and first setup

Use a Linux VPS with Docker Engine, Compose v2, OpenSSH, Bash, curl, jq and Certbot. Start with 2 vCPUs, 8 GiB RAM and 40 GiB of free disk. Allow inbound SSH on 22 and HTTP/HTTPS on 80/443. Point both DNS names at the VPS and keep ports 80 and 443 free for Nginx.

Uploads can reach 2.5 GiB. Keep at least 3 GiB free per simultaneous large upload for the API's disk-backed form buffer. Budget another 3 GiB per upload for Nginx temporary files if request buffering is enabled. Allow separate space for stored objects, PostgreSQL and backups. These volumes use the Docker data disk by default.

As the SSH deploy user, create `~/devora-staging` with mode 700 and put a copy of [staging/.env.example](staging/.env.example) there as `.env` with mode 600. The user needs access to Docker. Set the two domains, the matching HTTPS URLs and the secrets. Use different passwords for `postgres` and `devora_app`. The connection string must use the local Compose service and the application role.

```text
Host=database;Port=5432;Database=devora_staging;Username=devora_app;Password=<DEVORA_DB_PASSWORD>
```

Use a signing key of at least 32 UTF-8 bytes and an encryption key that is Base64 for exactly 32 random bytes. The API requires both at startup. Back up `FieldEncryption__Key` securely with the database backup. Losing this key makes encrypted data unreadable.

First startup creates the PostgreSQL extensions, the `devora` and `hangfire` schemas and the application tables. Keep the database, storage and ClamAV volumes between deployments. If the proxy subnet overlaps a VPS network, set `PROXY_SUBNET` to an unused CIDR and `PROXY_DYNAMIC_RANGE` to a smaller CIDR inside it. Choose a `PROXY_ADDRESS` inside the subnet and outside the dynamic range. The API trusts that one Nginx address.

## TLS

Create the ACME webroot and issue one certificate for both names before the first deploy. Set the shell variables below to the same DNS names as in `.env`.

```bash
sudo mkdir -p /var/www/devora-acme
sudo certbot certonly --standalone --cert-name "$STAGING_DOMAIN" \
  -d "$STAGING_DOMAIN" -d "$STORAGE_DOMAIN"
```

After the first deploy, change renewal to the Nginx webroot. Enable the Certbot renewal timer and check renewal with a dry run.

```bash
sudo certbot reconfigure --cert-name "$STAGING_DOMAIN" \
  --webroot --webroot-path /var/www/devora-acme
sudo certbot renew --dry-run
```

Install an executable Certbot deploy hook under `/etc/letsencrypt/renewal-hooks/deploy/` to reload Nginx after renewal. The hook can run `docker exec devora-staging-nginx-1 nginx -s reload`. Keep the entire Certbot tree mounted so the certificate symlinks work.

## GitHub and deploy

Set these GitHub repository secrets.

| Secret | Value |
| --- | --- |
| `STAGING_SSH_HOST` | VPS hostname or IP on port 22 |
| `STAGING_SSH_USER` | Deploy user on the VPS |
| `STAGING_SSH_KEY` | Private key for that user |
| `STAGING_SSH_KNOWN_HOSTS` | OpenSSH known_hosts entry for the exact host, verified from the VPS console |

The workflow publishes commit-tagged images to GHCR. Give the deploy user access to pull both packages. For private packages, run `docker login ghcr.io` on the VPS as the deploy user with a token that has `read:packages`. Keep application and database secrets in the server's `.env`.

Set the GitHub repository variable `STAGING_ENABLED` to `true` when the VPS, domains, certificates and secrets are ready. A push to `main` with passing CI publishes and deploys the two images. The deploy script checks readiness over HTTPS and updates the `current` symlink after success. Check the public app, `/health/ready` and a signed download from outside the VPS before marking DVR-77 Done.

## Roll back and view logs

From `~/devora-staging`, run the deploy script from a previous release with its full SHA. This restores its images and config against the same volumes. Check database compatibility first.

```bash
tag=<previous-commit-sha>
bash "releases/$tag/deploy/staging/deploy.sh" "$tag"
```

Set the active image tag before running Compose commands from the same directory.

```bash
export IMAGE_TAG="$(basename "$(realpath current)")"
docker compose --env-file .env -f current/deploy/staging/compose.yaml ps
docker compose --env-file .env -f current/deploy/staging/compose.yaml logs --tail=100 -f api nginx
```

If a deploy stops before switching `current`, use its release directory and SHA when reading logs.

## Apply a schema change

Review the SQL and back up staging first. Apply the reviewed change as `devora_app` before deploying code that needs it. Use a temporary SQL file with only the change, and keep `docs/db/schema.sql` as the source of truth for fresh databases.

```bash
docker compose --env-file .env -f current/deploy/staging/compose.yaml \
  exec -T database sh -c 'PGPASSWORD="$DEVORA_DB_PASSWORD" exec psql \
    -h 127.0.0.1 -U devora_app -d devora_staging -v ON_ERROR_STOP=1 \
    --single-transaction -f -' < change.sql
```

DEVORA uses database-first SQL. Apply changes through PostgreSQL and scaffold entities from the updated schema.
