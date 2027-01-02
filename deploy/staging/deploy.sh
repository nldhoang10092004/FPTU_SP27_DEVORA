#!/usr/bin/env bash
set -euo pipefail

export IMAGE_TAG="${1:?Pass an image commit SHA}"
if [[ ! "$IMAGE_TAG" =~ ^([0-9a-f]{40}|[0-9a-f]{64})$ ]]; then
    echo "Use a full commit SHA as the image tag." >&2
    exit 1
fi

root="$HOME/devora-staging"
release="$root/releases/$IMAGE_TAG"
compose=(docker compose --env-file "$root/.env" -f "$release/deploy/staging/compose.yaml")

exec 9>"$root/deploy.lock"
flock 9

"${compose[@]}" config --quiet
"${compose[@]}" pull
"${compose[@]}" run --rm storage-setup
"${compose[@]}" up -d --wait --wait-timeout 360 database storage clamav api web nginx
"${compose[@]}" exec -T nginx nginx -t

domain=$("${compose[@]}" exec -T nginx printenv STAGING_DOMAIN)
curl --fail --silent --show-error --retry 6 --retry-all-errors --max-time 10 \
    --resolve "$domain:443:127.0.0.1" "https://$domain/health/ready" |
    jq -e '.checks.database == "Healthy" and .checks.storage == "Healthy" and .checks["malware-scanner"] == "Healthy"'

ln -sfnT "$release" "$root/current"
