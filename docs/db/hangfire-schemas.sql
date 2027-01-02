-- DVR-61: schemas for the background job tables of Hangfire.
-- Hangfire creates and upgrades its own tables, so they are not part of schema.sql and are not scaffolded.
-- Members cannot create schemas themselves: the owner of the database runs this file once.
-- Running it again changes nothing.
--
-- Each member has a separate schema. With a shared schema, the API of one member would take
-- the jobs of another member and look for the files in the wrong database schema and storage.

CREATE SCHEMA IF NOT EXISTS hangfire           AUTHORIZATION duyhoang;   -- for the main schema `devora`
CREATE SCHEMA IF NOT EXISTS hangfire_duyhoang  AUTHORIZATION duyhoang;
CREATE SCHEMA IF NOT EXISTS hangfire_kimhuan   AUTHORIZATION kimhuan;
CREATE SCHEMA IF NOT EXISTS hangfire_dangtrung AUTHORIZATION dangtrung;
CREATE SCHEMA IF NOT EXISTS hangfire_thanhtra  AUTHORIZATION thanhtra;
CREATE SCHEMA IF NOT EXISTS hangfire_baophuc   AUTHORIZATION baophuc;
