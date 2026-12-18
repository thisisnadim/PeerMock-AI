#!/bin/sh

set -eu

cd "$(dirname "$0")/.."

if [ ! -f .env ]; then
    umask 077
    set -C

    DB_PASSWORD=$(openssl rand -hex 24)
    JWT_SECRET=$(openssl rand -hex 48)

    sed \
        -e "s/^POSTGRES_PASSWORD=$/POSTGRES_PASSWORD=$DB_PASSWORD/" \
        -e "s/^JWT_KEY=$/JWT_KEY=$JWT_SECRET/" \
        .env.example > .env

    echo "Environment file created successfully."
else
    echo "Existing environment file preserved."
fi

docker compose config --quiet

docker compose up --build -d

docker compose ps

echo "PeerMock containers started."
echo "Test the readiness endpoint in Postman."