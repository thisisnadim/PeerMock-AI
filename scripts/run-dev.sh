#!/bin/sh

set -eu

cd "$(dirname "$0")/.."

if [ ! -f .env ]; then
    echo ".env file is missing"
    exit 1
fi

read_setting() {
    awk -v key="$1" 'index($0, key "=") == 1 {
        sub(/^[^=]*=/, "")
        sub(/\r$/, "")
        print
        exit
    }' .env
}

POSTGRES_DB=$(read_setting POSTGRES_DB)
POSTGRES_USER=$(read_setting POSTGRES_USER)
POSTGRES_PASSWORD=$(read_setting POSTGRES_PASSWORD)
POSTGRES_PORT=$(read_setting POSTGRES_PORT)
API_PORT=$(read_setting API_PORT)

: "${POSTGRES_DB:?Database name is missing}"
: "${POSTGRES_USER:?Database user is missing}"
: "${POSTGRES_PASSWORD:?Database password is missing}"
: "${POSTGRES_PORT:?Database port is missing}"
: "${API_PORT:?API port is missing}"

export ConnectionStrings__DefaultConnection="Host=127.0.0.1;Port=${POSTGRES_PORT};Database=${POSTGRES_DB};Username=${POSTGRES_USER};Password=${POSTGRES_PASSWORD}"

export ASPNETCORE_ENVIRONMENT=Development
export ASPNETCORE_URLS="http://127.0.0.1:${API_PORT}"

export Jwt__Key="${JWT_KEY:?JWT_KEY is required}"
export Jwt__Issuer="${JWT_ISSUER:-PeerMock.API}"
export Jwt__Audience="${JWT_AUDIENCE:-PeerMock.Client}"
export Jwt__ExpirationMinutes="${JWT_EXPIRATION_MINUTES:-60}"

dotnet run --project src/PeerMock.API --no-launch-profile