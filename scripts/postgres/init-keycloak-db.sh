#!/bin/sh
# Creates the dedicated Keycloak role and database on first Postgres init.
# Runs from /docker-entrypoint-initdb.d, so it only executes on a fresh
# data volume; every statement is idempotent if run again by hand.
psql -v ON_ERROR_STOP=1 \
    -v keycloak_db="$KEYCLOAK_DB" \
    -v keycloak_user="$KEYCLOAK_DB_USER" \
    -v keycloak_password="$KEYCLOAK_DB_PASSWORD" \
    --username "$POSTGRES_USER" --dbname "$POSTGRES_DB" <<-EOSQL
	SELECT format('CREATE ROLE %I LOGIN PASSWORD %L', :'keycloak_user', :'keycloak_password')
	WHERE NOT EXISTS (SELECT FROM pg_roles WHERE rolname = :'keycloak_user') \gexec
	SELECT format('ALTER ROLE %I WITH LOGIN PASSWORD %L', :'keycloak_user', :'keycloak_password') \gexec
	SELECT format('CREATE DATABASE %I OWNER %I', :'keycloak_db', :'keycloak_user')
	WHERE NOT EXISTS (SELECT FROM pg_database WHERE datname = :'keycloak_db') \gexec
EOSQL
