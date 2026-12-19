-- =============================================================================
-- DEVORA — bootstrap DB dùng chung (dev) trên VPS
-- Tạo: database `devora`, 6 role đăng nhập + group `devora_team`, 6 schema, extension, quyền.
-- KHÔNG tạo bảng nghiệp vụ: bảng của mọi schema tạo bằng schema.sql (DB-first, không dùng EF Core migrations — DVR-25).
-- KHÔNG chứa mật khẩu (repo public). Truyền qua biến psql, ví dụ:
--
--   sudo -u postgres psql -v ON_ERROR_STOP=1 \
--     -v pw_duyhoang='...' -v pw_kimhuan='...' -v pw_dangtrung='...' \
--     -v pw_thanhtra='...' -v pw_baophuc='...' \
--     -v grant_read=on \
--     -f db.sql
--
-- grant_read=on  : mọi thành viên được SELECT các schema khác + `devora` (D2)
-- grant_read=off : mỗi người chỉ thấy schema của mình
-- Trạng thái: ĐÃ ÁP DỤNG trên VPS 05/12/2026 (thiết kế chi tiết: tài liệu nội bộ của nhóm)
-- =============================================================================
\set ON_ERROR_STOP on
\if :{?grant_read}
\else
  \set grant_read on
\endif

-- ---------- Roles (cluster-level) ----------
CREATE ROLE devora_team NOLOGIN;

-- duyhoang: admin của đồ án. Không SUPERUSER (xem D5).
CREATE ROLE duyhoang  LOGIN CREATEROLE NOSUPERUSER NOCREATEDB CONNECTION LIMIT 30 PASSWORD :'pw_duyhoang';
CREATE ROLE kimhuan   LOGIN NOSUPERUSER NOCREATEDB NOCREATEROLE CONNECTION LIMIT 20 PASSWORD :'pw_kimhuan';
CREATE ROLE dangtrung LOGIN NOSUPERUSER NOCREATEDB NOCREATEROLE CONNECTION LIMIT 20 PASSWORD :'pw_dangtrung';
CREATE ROLE thanhtra  LOGIN NOSUPERUSER NOCREATEDB NOCREATEROLE CONNECTION LIMIT 20 PASSWORD :'pw_thanhtra';
CREATE ROLE baophuc   LOGIN NOSUPERUSER NOCREATEDB NOCREATEROLE CONNECTION LIMIT 20 PASSWORD :'pw_baophuc';

GRANT devora_team TO duyhoang, kimhuan, dangtrung, thanhtra, baophuc;

-- duyhoang là thành viên của 4 role còn lại (INHERIT) => có quyền owner trên schema/bảng của họ.
-- ADMIN OPTION + CREATEROLE => duyhoang reset được mật khẩu / khoá đăng nhập của thành viên (PG16+).
GRANT kimhuan, dangtrung, thanhtra, baophuc TO duyhoang WITH ADMIN OPTION;

-- ---------- Database ----------
CREATE DATABASE devora OWNER duyhoang ENCODING 'UTF8' TEMPLATE template0;

\connect devora

REVOKE ALL ON DATABASE devora FROM PUBLIC;
GRANT CONNECT, TEMPORARY ON DATABASE devora TO devora_team;

-- public: chỉ chứa extension, không ai được tạo object.
REVOKE CREATE ON SCHEMA public FROM PUBLIC;
REVOKE ALL    ON SCHEMA public FROM PUBLIC;
GRANT  USAGE  ON SCHEMA public TO devora_team;

CREATE EXTENSION IF NOT EXISTS vector   WITH SCHEMA public;
CREATE EXTENSION IF NOT EXISTS citext   WITH SCHEMA public;
CREATE EXTENSION IF NOT EXISTS pg_trgm  WITH SCHEMA public;
CREATE EXTENSION IF NOT EXISTS unaccent WITH SCHEMA public;
CREATE EXTENSION IF NOT EXISTS pgcrypto WITH SCHEMA public;

-- ---------- Schemas ----------
CREATE SCHEMA devora    AUTHORIZATION duyhoang;   -- schema chính
CREATE SCHEMA duyhoang  AUTHORIZATION duyhoang;
CREATE SCHEMA kimhuan   AUTHORIZATION kimhuan;
CREATE SCHEMA dangtrung AUTHORIZATION dangtrung;
CREATE SCHEMA thanhtra  AUTHORIZATION thanhtra;
CREATE SCHEMA baophuc   AUTHORIZATION baophuc;

-- Owner có sẵn CREATE/USAGE trên schema của mình; không cấp CREATE cho ai khác.

-- search_path: tạo bảng không ghi schema => rơi vào schema của chính mình.
ALTER ROLE duyhoang  IN DATABASE devora SET search_path = devora, public;
ALTER ROLE kimhuan   IN DATABASE devora SET search_path = kimhuan, public;
ALTER ROLE dangtrung IN DATABASE devora SET search_path = dangtrung, public;
ALTER ROLE thanhtra  IN DATABASE devora SET search_path = thanhtra, public;
ALTER ROLE baophuc   IN DATABASE devora SET search_path = baophuc, public;

-- ---------- Quyền đọc chéo (D2) ----------
\if :grant_read
GRANT USAGE ON SCHEMA devora, duyhoang, kimhuan, dangtrung, thanhtra, baophuc TO devora_team;

-- Bảng/sequence tạo SAU này cũng tự được SELECT (default privileges theo người tạo).
ALTER DEFAULT PRIVILEGES FOR ROLE duyhoang  GRANT SELECT ON TABLES    TO devora_team;
ALTER DEFAULT PRIVILEGES FOR ROLE duyhoang  GRANT SELECT ON SEQUENCES TO devora_team;
ALTER DEFAULT PRIVILEGES FOR ROLE kimhuan   IN SCHEMA kimhuan   GRANT SELECT ON TABLES    TO devora_team;
ALTER DEFAULT PRIVILEGES FOR ROLE kimhuan   IN SCHEMA kimhuan   GRANT SELECT ON SEQUENCES TO devora_team;
ALTER DEFAULT PRIVILEGES FOR ROLE dangtrung IN SCHEMA dangtrung GRANT SELECT ON TABLES    TO devora_team;
ALTER DEFAULT PRIVILEGES FOR ROLE dangtrung IN SCHEMA dangtrung GRANT SELECT ON SEQUENCES TO devora_team;
ALTER DEFAULT PRIVILEGES FOR ROLE thanhtra  IN SCHEMA thanhtra  GRANT SELECT ON TABLES    TO devora_team;
ALTER DEFAULT PRIVILEGES FOR ROLE thanhtra  IN SCHEMA thanhtra  GRANT SELECT ON SEQUENCES TO devora_team;
ALTER DEFAULT PRIVILEGES FOR ROLE baophuc   IN SCHEMA baophuc   GRANT SELECT ON TABLES    TO devora_team;
ALTER DEFAULT PRIVILEGES FOR ROLE baophuc   IN SCHEMA baophuc   GRANT SELECT ON SEQUENCES TO devora_team;
\endif

-- ---------- Kiểm tra nhanh ----------
SELECT n.nspname AS schema, pg_get_userbyid(n.nspowner) AS owner, n.nspacl AS acl
FROM pg_namespace n
WHERE n.nspname IN ('public','devora','duyhoang','kimhuan','dangtrung','thanhtra','baophuc')
ORDER BY 1;
