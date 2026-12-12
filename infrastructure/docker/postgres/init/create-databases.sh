#!/usr/bin/env bash
set -euo pipefail

if [[ -z "${POSTGRES_MULTIPLE_DATABASES:-}" ]]; then
  exit 0
fi

IFS=',' read -ra databases <<< "$POSTGRES_MULTIPLE_DATABASES"

for database in "${databases[@]}"; do
  database="$(echo "$database" | xargs)"

  if [[ ! "$database" =~ ^[a-z0-9_]+$ ]]; then
    echo "Invalid database name: '$database'" >&2
    exit 1
  fi

  echo "Creating database '$database'"

  psql -v ON_ERROR_STOP=1 --username "$POSTGRES_USER" --dbname postgres <<EOSQL
SELECT 'CREATE DATABASE "$database"'
WHERE NOT EXISTS (SELECT FROM pg_database WHERE datname = '$database')\gexec
EOSQL
done