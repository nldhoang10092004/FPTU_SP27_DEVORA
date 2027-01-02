#!/usr/bin/env bash
set -euo pipefail

# Synthetic settings for disposable containers on the runner.
export GHCR_IMAGE_PREFIX=devora-ci IMAGE_TAG="$GITHUB_SHA"
export STAGING_DOMAIN=app.devora.test STORAGE_DOMAIN=files.devora.test
export TLS_DIR="$RUNNER_TEMP/devora-tls" ACME_WEBROOT="$RUNNER_TEMP/devora-acme"
export POSTGRES_PASSWORD="ci-$(openssl rand -hex 16)"
export DEVORA_DB_PASSWORD="ci-$(openssl rand -hex 16)"
export ConnectionStrings__DevoraDb="Host=database;Database=devora_staging;Username=devora_app;Password=$DEVORA_DB_PASSWORD"
export Authentication__SigningKey="$(openssl rand -base64 32)"
export FieldEncryption__Key="$(openssl rand -base64 32)"
export Storage__AccessKey="ci-$(openssl rand -hex 8)"
export Storage__SecretKey="ci-$(openssl rand -hex 16)"
export Storage__ServiceUrl=http://storage:9000
export Storage__PublicEndpointUrl="https://$STORAGE_DOMAIN"
export Storage__PublicBucket=devora-public Storage__PrivateBucket=devora-private
export Cors__AllowedOrigins__0="https://$STAGING_DOMAIN"

cert_dir="$TLS_DIR/live/$STAGING_DOMAIN"
mkdir -p "$cert_dir" "$ACME_WEBROOT"
openssl req -x509 -nodes -newkey rsa:2048 -days 1 -subj "/CN=$STAGING_DOMAIN" \
    -addext "subjectAltName=DNS:$STAGING_DOMAIN,DNS:$STORAGE_DOMAIN" \
    -keyout "$cert_dir/privkey.pem" -out "$cert_dir/fullchain.pem"

compose=(docker compose -f deploy/staging/compose.yaml)
cleanup() {
    local result=$?
    if (( result != 0 )); then
        "${compose[@]}" ps -a || true
        "${compose[@]}" logs --tail=80 || true
    fi
    "${compose[@]}" down --volumes
}
trap cleanup EXIT

"${compose[@]}" config --quiet
"${compose[@]}" up -d --wait --wait-timeout 120 database api web
"${compose[@]}" run --rm nginx nginx -t
"${compose[@]}" up -d --wait --wait-timeout 120 nginx
"${compose[@]}" run --rm storage-setup

https=(curl --silent --show-error --fail --max-time 15 --cacert "$cert_dir/fullchain.pem"
    --resolve "$STAGING_DOMAIN:443:127.0.0.1" --resolve "$STORAGE_DOMAIN:443:127.0.0.1")
redirect=$(curl --silent --show-error --max-time 10 --output /dev/null --write-out '%{redirect_url}' \
    --resolve "$STAGING_DOMAIN:80:127.0.0.1" "http://$STAGING_DOMAIN/")
[[ "$redirect" == "https://$STAGING_DOMAIN/" ]]
"${https[@]}" "https://$STAGING_DOMAIN/" > /dev/null
"${https[@]}" "https://$STAGING_DOMAIN/health/ready" |
    jq -e '.checks.database == "Healthy" and .checks.storage == "Healthy"'

# Exercise the public hostname with a real signature for a private object.
signed_url=$("${compose[@]}" run --rm -T -e "PUBLIC_ENDPOINT=$Storage__PublicEndpointUrl" \
    --entrypoint /bin/sh storage-setup -ec '
        aws configure set default.s3.addressing_style path
        printf "synthetic staging smoke test" > /tmp/payload
        aws --endpoint-url "$STORAGE_URL" s3api put-object --bucket "$PRIVATE_BUCKET" \
            --key "smoke/signed download.txt" --body /tmp/payload > /dev/null
        aws --endpoint-url "$PUBLIC_ENDPOINT" s3 presign \
            "s3://$PRIVATE_BUCKET/smoke/signed download.txt" --expires-in 60
    ')
[[ "$("${https[@]}" "$signed_url")" == "synthetic staging smoke test" ]]

"${compose[@]}" stop storage
status_code=$("${https[@]}" --output "$RUNNER_TEMP/devora-ready.json" --write-out '%{http_code}' \
    "https://$STAGING_DOMAIN/health/ready")
[[ "$status_code" == 200 ]]
jq -e '.status == "Degraded" and .checks.storage == "Degraded"' "$RUNNER_TEMP/devora-ready.json"
