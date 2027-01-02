#!/bin/sh
# Creates the public and the private bucket. Only objects in the public bucket can be read without signing in.
set -eu

storage() {
    aws --endpoint-url "$STORAGE_URL" "$@"
}

attempts_left=30
until storage s3api list-buckets > /dev/null 2>&1; do
    attempts_left=$((attempts_left - 1))
    if [ "$attempts_left" -eq 0 ]; then
        echo "The storage did not answer in time." >&2
        exit 1
    fi
    sleep 2
done

for bucket in "$PUBLIC_BUCKET" "$PRIVATE_BUCKET"; do
    if ! storage s3api head-bucket --bucket "$bucket" > /dev/null 2>&1; then
        storage s3api create-bucket --bucket "$bucket"
    fi
done

storage s3api put-bucket-policy --bucket "$PUBLIC_BUCKET" --policy "{
  \"Version\": \"2012-10-17\",
  \"Statement\": [{
    \"Effect\": \"Allow\",
    \"Principal\": {\"AWS\": [\"*\"]},
    \"Action\": [\"s3:GetObject\"],
    \"Resource\": [\"arn:aws:s3:::$PUBLIC_BUCKET/*\"]
  }]
}"

echo "Storage buckets are ready."
