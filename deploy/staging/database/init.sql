\set ON_ERROR_STOP on
\getenv app_password DEVORA_DB_PASSWORD

BEGIN;

CREATE EXTENSION IF NOT EXISTS vector WITH SCHEMA public;
CREATE EXTENSION IF NOT EXISTS citext WITH SCHEMA public;
CREATE EXTENSION IF NOT EXISTS pg_trgm WITH SCHEMA public;
CREATE EXTENSION IF NOT EXISTS unaccent WITH SCHEMA public;
CREATE EXTENSION IF NOT EXISTS pgcrypto WITH SCHEMA public;

CREATE ROLE devora_app LOGIN NOSUPERUSER NOCREATEDB NOCREATEROLE PASSWORD :'app_password';
ALTER ROLE devora_app IN DATABASE devora_staging SET search_path = devora, public;

CREATE SCHEMA devora AUTHORIZATION devora_app;
CREATE SCHEMA hangfire AUTHORIZATION devora_app;

SET LOCAL ROLE devora_app;
SET LOCAL search_path = devora, public;
\i /bootstrap/schema.sql

COMMIT;
