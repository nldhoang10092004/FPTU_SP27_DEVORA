-- =============================================================================
-- DEVORA — schema khởi tạo (DB-first). Nguồn để scaffold entity về be/src/Devora.Data.
-- KHÔNG ghi tên schema: bảng được tạo trong schema đầu tiên của search_path.
-- Áp cho 1 schema (chạy bằng postgres, owner = chủ schema):
--
--   SET ROLE <owner>; SET search_path = <schema>, public;
--   \i schema.sql
--
-- Yêu cầu: extension vector, citext, pg_trgm, unaccent, pgcrypto ở schema public (db.sql).
-- Quy ước: id uuid; tiền VND nguyên bigint + currency; thời gian timestamptz;
--          enum = varchar + CHECK, giá trị UPPER_SNAKE.
-- Phần tiền/escrow/ledger/auth/dispute: BẮT BUỘC người trong nhóm review thủ công (AI Use Declaration 3.6.2).
-- =============================================================================

-- ---------- Hàm dùng chung ----------
CREATE FUNCTION fn_touch_updated_at() RETURNS trigger LANGUAGE plpgsql AS $$
BEGIN
    NEW.updated_at := now();
    RETURN NEW;
END $$;

CREATE FUNCTION fn_reject_mutation() RETURNS trigger LANGUAGE plpgsql AS $$
BEGIN
    RAISE EXCEPTION '% is append-only (% not allowed)', TG_TABLE_NAME, TG_OP USING ERRCODE = '42501';
END $$;

-- unaccent bản IMMUTABLE để dùng trong cột generated (tìm kiếm tiếng Việt không dấu)
CREATE FUNCTION f_unaccent(text) RETURNS text LANGUAGE sql IMMUTABLE PARALLEL SAFE STRICT AS
$$ SELECT public.unaccent('public.unaccent'::regdictionary, $1) $$;

-- =============================================================================
-- A. Accounts & Roles
-- =============================================================================
CREATE TABLE users (
    id                  uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    email               citext NOT NULL,
    username            varchar(40) NOT NULL,
    password_hash       text,
    display_name        varchar(100) NOT NULL,
    avatar_key          text,
    bio                 varchar(2000),
    phone               varchar(20),
    email_verified_at   timestamptz,
    phone_verified_at   timestamptz,
    status              varchar(20) NOT NULL DEFAULT 'ACTIVE',
    security_stamp      uuid NOT NULL DEFAULT gen_random_uuid(),
    access_failed_count integer NOT NULL DEFAULT 0,
    lockout_end_at      timestamptz,
    google_subject      varchar(255),
    last_login_at       timestamptz,
    password_changed_at timestamptz,
    created_at          timestamptz NOT NULL DEFAULT now(),
    updated_at          timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT uq_users_email UNIQUE (email),
    CONSTRAINT uq_users_username UNIQUE (username),
    CONSTRAINT ck_users_username CHECK (username ~ '^[a-z][a-z0-9_]{2,39}$'),
    CONSTRAINT ck_users_status CHECK (status IN ('ACTIVE','LOCKED','BANNED')),
    CONSTRAINT ck_users_login_method CHECK (password_hash IS NOT NULL OR google_subject IS NOT NULL),
    CONSTRAINT ck_users_failed CHECK (access_failed_count >= 0),
    CONSTRAINT ck_users_phone CHECK (phone IS NULL OR phone ~ '^\+?[0-9]{8,15}$')
);
CREATE UNIQUE INDEX ux_users_google_subject ON users (google_subject) WHERE google_subject IS NOT NULL;

CREATE TABLE roles (
    id   uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    name varchar(20) NOT NULL,
    CONSTRAINT uq_roles_name UNIQUE (name),
    CONSTRAINT ck_roles_name CHECK (name IN ('BUYER','SELLER','ADMIN'))
);

CREATE TABLE user_roles (
    user_id    uuid NOT NULL REFERENCES users (id) ON DELETE CASCADE,
    role_id    uuid NOT NULL REFERENCES roles (id),
    created_at timestamptz NOT NULL DEFAULT now(),
    PRIMARY KEY (user_id, role_id)
);
CREATE INDEX ix_user_roles_role ON user_roles (role_id);

CREATE TABLE otp_codes (
    id           uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id      uuid REFERENCES users (id) ON DELETE CASCADE,
    target       varchar(320) NOT NULL,
    purpose      varchar(20) NOT NULL,
    code_hash    text NOT NULL,
    expires_at   timestamptz NOT NULL,
    attempts     integer NOT NULL DEFAULT 0,
    last_sent_at timestamptz NOT NULL DEFAULT now(),
    consumed_at  timestamptz,
    created_at   timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT ck_otp_codes_purpose CHECK (purpose IN ('VERIFY_EMAIL','VERIFY_PHONE','RESET_PASSWORD')),
    CONSTRAINT ck_otp_codes_attempts CHECK (attempts >= 0),
    CONSTRAINT ck_otp_codes_expiry CHECK (expires_at > created_at)
);
CREATE INDEX ix_otp_codes_target ON otp_codes (target, purpose, created_at DESC);
CREATE INDEX ix_otp_codes_user ON otp_codes (user_id);

CREATE TABLE user_sessions (
    id             uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id        uuid NOT NULL REFERENCES users (id) ON DELETE CASCADE,
    security_stamp uuid NOT NULL,
    client_type    varchar(10) NOT NULL,
    device_name    varchar(200),
    user_agent     varchar(512),
    ip_enc         bytea,
    last_seen_at   timestamptz NOT NULL DEFAULT now(),
    expires_at     timestamptz NOT NULL,
    revoked_at     timestamptz,
    revoke_reason  varchar(20),
    created_at     timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT ck_user_sessions_client CHECK (client_type IN ('WEB','MOBILE')),
    CONSTRAINT ck_user_sessions_revoke_reason CHECK (revoke_reason IN ('LOGOUT','LOGOUT_ALL','PASSWORD_CHANGE','TOKEN_REUSE','ADMIN','SECURITY_CHANGE')),
    CONSTRAINT ck_user_sessions_revoked CHECK ((revoked_at IS NULL) = (revoke_reason IS NULL)),
    CONSTRAINT ck_user_sessions_expiry CHECK (expires_at > created_at)
);
CREATE INDEX ix_user_sessions_user ON user_sessions (user_id, created_at DESC);
CREATE INDEX ix_user_sessions_expiry ON user_sessions (expires_at);

CREATE TABLE refresh_tokens (
    id              uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    session_id      uuid NOT NULL REFERENCES user_sessions (id) ON DELETE CASCADE,
    token_hash      bytea NOT NULL,
    parent_token_id uuid REFERENCES refresh_tokens (id),
    expires_at      timestamptz NOT NULL,
    consumed_at     timestamptz,
    revoked_at      timestamptz,
    created_at      timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT uq_refresh_tokens_hash UNIQUE (token_hash),
    CONSTRAINT uq_refresh_tokens_parent UNIQUE (parent_token_id),
    CONSTRAINT ck_refresh_tokens_hash CHECK (octet_length(token_hash) = 32),
    CONSTRAINT ck_refresh_tokens_parent CHECK (parent_token_id IS NULL OR parent_token_id <> id),
    CONSTRAINT ck_refresh_tokens_expiry CHECK (expires_at > created_at)
);
-- mỗi session chỉ có 1 token hiện hành (chưa dùng, chưa thu hồi)
CREATE UNIQUE INDEX ux_refresh_tokens_current ON refresh_tokens (session_id) WHERE consumed_at IS NULL AND revoked_at IS NULL;
CREATE INDEX ix_refresh_tokens_expiry ON refresh_tokens (expires_at);

CREATE TABLE device_push_tokens (
    id           uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id      uuid NOT NULL REFERENCES users (id) ON DELETE CASCADE,
    expo_token   varchar(255) NOT NULL,
    platform     varchar(10) NOT NULL DEFAULT 'ANDROID',
    last_seen_at timestamptz NOT NULL DEFAULT now(),
    revoked_at   timestamptz,
    created_at   timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT uq_device_push_tokens_token UNIQUE (expo_token),
    CONSTRAINT ck_device_push_tokens_platform CHECK (platform IN ('ANDROID'))
);
CREATE INDEX ix_device_push_tokens_user ON device_push_tokens (user_id) WHERE revoked_at IS NULL;

-- =============================================================================
-- B. Seller Workspace & Verification
-- =============================================================================
CREATE TABLE seller_profiles (
    user_id             uuid PRIMARY KEY REFERENCES users (id),
    shop_name           varchar(100) NOT NULL,
    portfolio_url       varchar(2048),
    bio                 varchar(2000),
    specialties         text[] NOT NULL DEFAULT '{}',
    verification_status varchar(20) NOT NULL DEFAULT 'UNVERIFIED',
    verified_at         timestamptz,
    suspended_at        timestamptz,
    suspension_reason   varchar(500),
    created_at          timestamptz NOT NULL DEFAULT now(),
    updated_at          timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT ck_seller_profiles_shop_name CHECK (btrim(shop_name) <> ''),
    CONSTRAINT ck_seller_profiles_portfolio CHECK (portfolio_url IS NULL OR portfolio_url ~ '^https://\S+$'),
    CONSTRAINT ck_seller_profiles_specialties CHECK (cardinality(specialties) <= 10),
    CONSTRAINT ck_seller_profiles_status CHECK (verification_status IN ('UNVERIFIED','PENDING','VERIFIED','REJECTED','SUSPENDED')),
    CONSTRAINT ck_seller_profiles_verified CHECK (verification_status <> 'VERIFIED' OR verified_at IS NOT NULL),
    CONSTRAINT ck_seller_profiles_suspended CHECK ((verification_status = 'SUSPENDED') = (suspended_at IS NOT NULL AND suspension_reason IS NOT NULL))
);
CREATE UNIQUE INDEX ux_seller_profiles_shop_name ON seller_profiles (lower(shop_name));

CREATE TABLE seller_verifications (
    id              uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    seller_id       uuid NOT NULL REFERENCES seller_profiles (user_id),
    legal_name_enc  bytea NOT NULL,
    id_number_enc   bytea NOT NULL,
    id_document_key text NOT NULL,
    status          varchar(20) NOT NULL DEFAULT 'PENDING',
    reviewed_by     uuid REFERENCES users (id),
    reviewed_at     timestamptz,
    decision_reason varchar(1000),
    retention_until timestamptz,
    created_at      timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT ck_seller_verifications_status CHECK (status IN ('PENDING','APPROVED','REJECTED')),
    CONSTRAINT ck_seller_verifications_review CHECK ((status = 'PENDING') = (reviewed_at IS NULL)),
    CONSTRAINT ck_seller_verifications_reviewer CHECK (status = 'PENDING' OR reviewed_by IS NOT NULL),
    CONSTRAINT ck_seller_verifications_reason CHECK (status <> 'REJECTED' OR decision_reason IS NOT NULL)
);
CREATE INDEX ix_seller_verifications_seller ON seller_verifications (seller_id, created_at DESC);
CREATE UNIQUE INDEX ux_seller_verifications_pending ON seller_verifications (seller_id) WHERE status = 'PENDING';

-- =============================================================================
-- C. Catalog & Discovery
-- =============================================================================
CREATE TABLE categories (
    id          uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    name        varchar(100) NOT NULL,
    slug        varchar(120) NOT NULL,
    description varchar(1000),
    is_active   boolean NOT NULL DEFAULT true,
    created_at  timestamptz NOT NULL DEFAULT now(),
    updated_at  timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT uq_categories_slug UNIQUE (slug),
    CONSTRAINT ck_categories_name CHECK (btrim(name) <> ''),
    CONSTRAINT ck_categories_slug CHECK (slug ~ '^[a-z0-9]+(-[a-z0-9]+)*$')
);
CREATE UNIQUE INDEX ux_categories_name ON categories (lower(name));

CREATE TABLE tags (
    id         uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    name       varchar(50) NOT NULL,
    created_at timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT ck_tags_name CHECK (btrim(name) <> '')
);
CREATE UNIQUE INDEX ux_tags_name ON tags (lower(name));

CREATE TABLE products (
    id                       uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    seller_id                uuid NOT NULL REFERENCES seller_profiles (user_id),
    category_id              uuid NOT NULL REFERENCES categories (id),
    title                    varchar(200) NOT NULL,
    slug                     varchar(220) NOT NULL,
    description              text NOT NULL,
    price                    bigint NOT NULL,
    currency                 char(3) NOT NULL DEFAULT 'VND',
    license_type             varchar(20) NOT NULL,
    license_terms            text NOT NULL,
    originality_confirmed_at timestamptz NOT NULL,
    demo_url                 varchar(2048),
    tech_stack               text[] NOT NULL DEFAULT '{}',
    status                   varchar(20) NOT NULL DEFAULT 'DRAFT',
    current_version_id       uuid,           -- FK thêm sau product_versions
    published_at             timestamptz,
    takedown_reason          varchar(500),
    search_tsv               tsvector GENERATED ALWAYS AS (
                                 to_tsvector('simple', f_unaccent(coalesce(title, '') || ' ' || coalesce(description, '')))
                             ) STORED,
    created_at               timestamptz NOT NULL DEFAULT now(),
    updated_at               timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT uq_products_slug UNIQUE (slug),
    CONSTRAINT ck_products_title CHECK (btrim(title) <> ''),
    CONSTRAINT ck_products_price CHECK (price >= 0),
    CONSTRAINT ck_products_currency CHECK (currency = 'VND'),
    CONSTRAINT ck_products_license CHECK (license_type IN ('PERSONAL','COMMERCIAL')),
    CONSTRAINT ck_products_status CHECK (status IN ('DRAFT','PENDING_SCAN','PENDING_REVIEW','PUBLISHED','SUSPENDED','ARCHIVED')),
    CONSTRAINT ck_products_published CHECK (status <> 'PUBLISHED' OR (published_at IS NOT NULL AND current_version_id IS NOT NULL)),
    CONSTRAINT ck_products_suspended CHECK (status <> 'SUSPENDED' OR takedown_reason IS NOT NULL),
    CONSTRAINT ck_products_tech_stack CHECK (cardinality(tech_stack) <= 15)
);
CREATE INDEX ix_products_seller ON products (seller_id, created_at DESC);
CREATE INDEX ix_products_category ON products (category_id);
CREATE INDEX ix_products_published ON products (published_at DESC, id) WHERE status = 'PUBLISHED';
CREATE INDEX ix_products_search_tsv ON products USING gin (search_tsv);
CREATE INDEX ix_products_title_trgm ON products USING gin (f_unaccent(lower(title)) public.gin_trgm_ops);

CREATE TABLE product_tags (
    product_id uuid NOT NULL REFERENCES products (id) ON DELETE CASCADE,
    tag_id     uuid NOT NULL REFERENCES tags (id),
    PRIMARY KEY (product_id, tag_id)
);
CREATE INDEX ix_product_tags_tag ON product_tags (tag_id);

CREATE TABLE product_media (
    id          uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    product_id  uuid NOT NULL REFERENCES products (id) ON DELETE CASCADE,
    kind        varchar(10) NOT NULL,
    storage_key text NOT NULL,
    position    integer NOT NULL DEFAULT 0,
    created_at  timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT uq_product_media_position UNIQUE (product_id, position),
    CONSTRAINT ck_product_media_kind CHECK (kind IN ('COVER','GALLERY')),
    CONSTRAINT ck_product_media_position CHECK (position BETWEEN 0 AND 19)
);
CREATE UNIQUE INDEX ux_product_media_cover ON product_media (product_id) WHERE kind = 'COVER';

CREATE TABLE product_versions (
    id            uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    product_id    uuid NOT NULL REFERENCES products (id),
    version_label varchar(30) NOT NULL,
    changelog     varchar(4000),
    status        varchar(20) NOT NULL DEFAULT 'DRAFT',
    released_at   timestamptz,
    created_at    timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT uq_product_versions_label UNIQUE (product_id, version_label),
    CONSTRAINT uq_product_versions_id_product UNIQUE (id, product_id),
    CONSTRAINT ck_product_versions_label CHECK (version_label ~ '^[0-9A-Za-z.+-]{1,30}$'),
    CONSTRAINT ck_product_versions_status CHECK (status IN ('DRAFT','SCANNING','READY','REJECTED')),
    CONSTRAINT ck_product_versions_released CHECK (released_at IS NULL OR status = 'READY')
);

-- current_version phải là version của chính sản phẩm đó
ALTER TABLE products
    ADD CONSTRAINT fk_products_current_version FOREIGN KEY (current_version_id, id)
        REFERENCES product_versions (id, product_id);

CREATE TABLE stored_files (
    id           uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    uploaded_by  uuid NOT NULL REFERENCES users (id),
    purpose      varchar(30) NOT NULL,
    storage_key  text NOT NULL,
    file_name    varchar(255) NOT NULL,
    content_type varchar(100) NOT NULL,
    size_bytes   bigint NOT NULL,
    sha256       char(64) NOT NULL,
    scan_status  varchar(10) NOT NULL DEFAULT 'PENDING',
    scanned_at   timestamptz,
    created_at   timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT uq_stored_files_key UNIQUE (storage_key),
    CONSTRAINT ck_stored_files_purpose CHECK (purpose IN ('PRODUCT_VERSION','MILESTONE_DELIVERY')),
    CONSTRAINT ck_stored_files_size CHECK (size_bytes BETWEEN 1 AND 524288000),
    CONSTRAINT ck_stored_files_sha256 CHECK (sha256 ~ '^[0-9a-f]{64}$'),
    CONSTRAINT ck_stored_files_scan CHECK (scan_status IN ('PENDING','CLEAN','INFECTED','ERROR')),
    CONSTRAINT ck_stored_files_scanned CHECK ((scan_status = 'PENDING') = (scanned_at IS NULL))
);
CREATE INDEX ix_stored_files_pending ON stored_files (created_at) WHERE scan_status = 'PENDING';
CREATE INDEX ix_stored_files_uploader ON stored_files (uploaded_by);

CREATE TABLE product_version_files (
    version_id uuid NOT NULL REFERENCES product_versions (id),
    file_id    uuid NOT NULL REFERENCES stored_files (id),
    PRIMARY KEY (version_id, file_id)
);
CREATE INDEX ix_product_version_files_file ON product_version_files (file_id);

CREATE TABLE file_scan_results (
    id         uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    file_id    uuid NOT NULL REFERENCES stored_files (id),
    engine     varchar(50) NOT NULL,
    result     varchar(10) NOT NULL,
    signature  varchar(255),
    created_at timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT ck_file_scan_results_result CHECK (result IN ('CLEAN','INFECTED','ERROR')),
    CONSTRAINT ck_file_scan_results_signature CHECK (result <> 'INFECTED' OR signature IS NOT NULL)
);
CREATE INDEX ix_file_scan_results_file ON file_scan_results (file_id, created_at DESC);

CREATE TABLE product_embeddings (
    id         uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    product_id uuid NOT NULL REFERENCES products (id) ON DELETE CASCADE,
    version_id uuid REFERENCES product_versions (id),
    model      varchar(100) NOT NULL,
    chunk_no   integer NOT NULL,
    content    text NOT NULL,
    embedding  public.vector(1536) NOT NULL,   -- số chiều theo model embedding đã chọn
    created_at timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT uq_product_embeddings_chunk UNIQUE (product_id, model, chunk_no),
    CONSTRAINT ck_product_embeddings_chunk CHECK (chunk_no >= 0)
);
CREATE INDEX ix_product_embeddings_hnsw ON product_embeddings USING hnsw (embedding public.vector_cosine_ops);

-- =============================================================================
-- D. Verified Payment & Orders   (REVIEW THỦ CÔNG)
-- =============================================================================
-- custom_requests/contracts/milestones cần trước payment_attempts (FK milestone_id)
CREATE TABLE custom_requests (
    id                  uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    buyer_id            uuid NOT NULL REFERENCES users (id),
    category_id         uuid REFERENCES categories (id),
    title               varchar(200) NOT NULL,
    description         text NOT NULL,
    scope               text NOT NULL,
    deliverables        text NOT NULL,
    acceptance_criteria text NOT NULL,
    budget_min          bigint NOT NULL,
    budget_max          bigint NOT NULL,
    currency            char(3) NOT NULL DEFAULT 'VND',
    closes_at           timestamptz NOT NULL,
    status              varchar(20) NOT NULL DEFAULT 'OPEN',
    ai_draft_id         uuid,            -- FK thêm sau ai_request_drafts
    created_at          timestamptz NOT NULL DEFAULT now(),
    updated_at          timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT ck_custom_requests_title CHECK (btrim(title) <> ''),
    CONSTRAINT ck_custom_requests_budget CHECK (budget_min > 0 AND budget_min <= budget_max),
    CONSTRAINT ck_custom_requests_currency CHECK (currency = 'VND'),
    CONSTRAINT ck_custom_requests_closes CHECK (closes_at > created_at),
    CONSTRAINT ck_custom_requests_status CHECK (status IN ('OPEN','CLOSED','AWARDED','CANCELLED','EXPIRED'))
);
CREATE INDEX ix_custom_requests_buyer ON custom_requests (buyer_id, created_at DESC);
CREATE INDEX ix_custom_requests_open ON custom_requests (closes_at) WHERE status = 'OPEN';

CREATE TABLE bids (
    id            uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    request_id    uuid NOT NULL REFERENCES custom_requests (id),
    seller_id     uuid NOT NULL REFERENCES seller_profiles (user_id),
    amount        bigint NOT NULL,
    timeline_days integer NOT NULL,
    approach      text NOT NULL,
    status        varchar(20) NOT NULL DEFAULT 'ACTIVE',
    created_at    timestamptz NOT NULL DEFAULT now(),
    updated_at    timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT uq_bids_request_seller UNIQUE (request_id, seller_id),
    CONSTRAINT uq_bids_id_request UNIQUE (id, request_id),
    CONSTRAINT ck_bids_amount CHECK (amount > 0),
    CONSTRAINT ck_bids_timeline CHECK (timeline_days BETWEEN 1 AND 365),
    CONSTRAINT ck_bids_approach CHECK (btrim(approach) <> ''),
    CONSTRAINT ck_bids_status CHECK (status IN ('ACTIVE','WITHDRAWN','WON','LOST'))
);
CREATE INDEX ix_bids_seller ON bids (seller_id, created_at DESC);

-- lịch sử giá bid (chỉ được hạ giá trước closes_at — kiểm ở service)
CREATE TABLE bid_revisions (
    id            uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    bid_id        uuid NOT NULL REFERENCES bids (id),
    amount        bigint NOT NULL,
    timeline_days integer NOT NULL,
    created_at    timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT ck_bid_revisions_amount CHECK (amount > 0),
    CONSTRAINT ck_bid_revisions_timeline CHECK (timeline_days BETWEEN 1 AND 365)
);
CREATE INDEX ix_bid_revisions_bid ON bid_revisions (bid_id, created_at);

CREATE TABLE contracts (
    id             uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    request_id     uuid NOT NULL,
    bid_id         uuid NOT NULL,
    buyer_id       uuid NOT NULL REFERENCES users (id),
    seller_id      uuid NOT NULL REFERENCES seller_profiles (user_id),
    total_amount   bigint NOT NULL,
    currency       char(3) NOT NULL DEFAULT 'VND',
    revision_limit integer NOT NULL DEFAULT 2,
    terms_snapshot text NOT NULL,
    status         varchar(20) NOT NULL DEFAULT 'ACTIVE',
    cancelled_at   timestamptz,
    cancel_reason  varchar(1000),
    created_at     timestamptz NOT NULL DEFAULT now(),
    updated_at     timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT uq_contracts_request UNIQUE (request_id),
    CONSTRAINT uq_contracts_bid UNIQUE (bid_id),
    CONSTRAINT fk_contracts_bid_request FOREIGN KEY (bid_id, request_id) REFERENCES bids (id, request_id),
    CONSTRAINT ck_contracts_parties CHECK (buyer_id <> seller_id),
    CONSTRAINT ck_contracts_amount CHECK (total_amount > 0),
    CONSTRAINT ck_contracts_currency CHECK (currency = 'VND'),
    CONSTRAINT ck_contracts_revision_limit CHECK (revision_limit BETWEEN 0 AND 10),
    CONSTRAINT ck_contracts_status CHECK (status IN ('ACTIVE','COMPLETED','CANCELLED','ABANDONED')),
    CONSTRAINT ck_contracts_cancelled CHECK ((status IN ('CANCELLED','ABANDONED')) = (cancelled_at IS NOT NULL))
);
CREATE INDEX ix_contracts_buyer ON contracts (buyer_id);
CREATE INDEX ix_contracts_seller ON contracts (seller_id);

CREATE TABLE milestones (
    id                  uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    contract_id         uuid NOT NULL REFERENCES contracts (id),
    seq                 integer NOT NULL,
    title               varchar(200) NOT NULL,
    scope               text NOT NULL,
    acceptance_criteria text NOT NULL,
    amount              bigint NOT NULL,
    currency            char(3) NOT NULL DEFAULT 'VND',
    due_at              timestamptz NOT NULL,
    status              varchar(20) NOT NULL DEFAULT 'PROPOSED',
    revisions_used      integer NOT NULL DEFAULT 0,
    buyer_agreed_at     timestamptz,
    seller_agreed_at    timestamptz,
    created_at          timestamptz NOT NULL DEFAULT now(),
    updated_at          timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT uq_milestones_seq UNIQUE (contract_id, seq),
    CONSTRAINT ck_milestones_seq CHECK (seq >= 1),
    CONSTRAINT ck_milestones_amount CHECK (amount > 0),
    CONSTRAINT ck_milestones_currency CHECK (currency = 'VND'),
    CONSTRAINT ck_milestones_revisions CHECK (revisions_used >= 0),
    CONSTRAINT ck_milestones_status CHECK (status IN ('PROPOSED','AGREED','AWAITING_PAYMENT','FUNDED','DELIVERED','REVISION_REQUESTED','ACCEPTED','CANCELLED','DISPUTED')),
    CONSTRAINT ck_milestones_agreed CHECK (status IN ('PROPOSED','CANCELLED') OR (buyer_agreed_at IS NOT NULL AND seller_agreed_at IS NOT NULL))
);
CREATE INDEX ix_milestones_due ON milestones (due_at) WHERE status IN ('FUNDED','REVISION_REQUESTED');

CREATE TABLE payment_attempts (
    id               uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    purpose          varchar(20) NOT NULL,
    buyer_id         uuid NOT NULL REFERENCES users (id),
    product_id       uuid REFERENCES products (id),
    milestone_id     uuid REFERENCES milestones (id),
    reference_code   varchar(32) NOT NULL,      -- mã đối soát trong nội dung chuyển khoản SePay
    provider         varchar(10) NOT NULL DEFAULT 'SEPAY',
    expected_amount  bigint NOT NULL,
    currency         char(3) NOT NULL DEFAULT 'VND',
    fee_bps          integer NOT NULL,          -- phí chụp lúc checkout
    status           varchar(20) NOT NULL DEFAULT 'PENDING',
    expires_at       timestamptz NOT NULL,      -- link thanh toán 24h (đồng hồ riêng với escrow)
    paid_at          timestamptz,
    paid_amount      bigint,
    provider_txn_id  varchar(100),
    created_at       timestamptz NOT NULL DEFAULT now(),
    updated_at       timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT uq_payment_attempts_reference UNIQUE (reference_code),
    CONSTRAINT ck_payment_attempts_target CHECK (
        (purpose = 'PRODUCT_ORDER' AND product_id IS NOT NULL AND milestone_id IS NULL) OR
        (purpose = 'MILESTONE' AND milestone_id IS NOT NULL AND product_id IS NULL)),
    CONSTRAINT ck_payment_attempts_purpose CHECK (purpose IN ('PRODUCT_ORDER','MILESTONE')),
    CONSTRAINT ck_payment_attempts_provider CHECK (provider IN ('SEPAY')),
    CONSTRAINT ck_payment_attempts_amount CHECK (expected_amount > 0),
    CONSTRAINT ck_payment_attempts_currency CHECK (currency = 'VND'),
    CONSTRAINT ck_payment_attempts_fee CHECK (fee_bps BETWEEN 0 AND 10000),
    CONSTRAINT ck_payment_attempts_status CHECK (status IN ('PENDING','PAID','EXPIRED','CANCELLED','FAILED')),
    CONSTRAINT ck_payment_attempts_paid CHECK (
        (status = 'PAID') = (paid_at IS NOT NULL AND paid_amount IS NOT NULL AND provider_txn_id IS NOT NULL)),
    CONSTRAINT ck_payment_attempts_expiry CHECK (expires_at > created_at)
);
CREATE UNIQUE INDEX ux_payment_attempts_provider_txn ON payment_attempts (provider, provider_txn_id) WHERE provider_txn_id IS NOT NULL;
CREATE UNIQUE INDEX ux_payment_attempts_pending_product ON payment_attempts (buyer_id, product_id) WHERE status = 'PENDING' AND product_id IS NOT NULL;
CREATE UNIQUE INDEX ux_payment_attempts_open_milestone ON payment_attempts (milestone_id) WHERE status IN ('PENDING','PAID') AND milestone_id IS NOT NULL;
CREATE INDEX ix_payment_attempts_buyer ON payment_attempts (buyer_id, created_at DESC);
CREATE INDEX ix_payment_attempts_pending_expiry ON payment_attempts (expires_at) WHERE status = 'PENDING';

-- mọi webhook nhận được (kể cả trùng / không khớp) — idempotency theo provider_txn_id
CREATE TABLE payment_webhook_events (
    id                 uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    provider           varchar(10) NOT NULL DEFAULT 'SEPAY',
    provider_txn_id    varchar(100) NOT NULL,
    raw_payload        jsonb NOT NULL,
    signature_valid    boolean NOT NULL,
    outcome            varchar(20) NOT NULL DEFAULT 'PENDING',
    error              varchar(1000),
    payment_attempt_id uuid REFERENCES payment_attempts (id),
    received_at        timestamptz NOT NULL DEFAULT now(),
    processed_at       timestamptz,
    CONSTRAINT uq_payment_webhook_events_txn UNIQUE (provider, provider_txn_id),
    CONSTRAINT ck_payment_webhook_events_provider CHECK (provider IN ('SEPAY')),
    CONSTRAINT ck_payment_webhook_events_outcome CHECK (outcome IN ('PENDING','PROCESSED','DUPLICATE','REJECTED','UNMATCHED')),
    CONSTRAINT ck_payment_webhook_events_processed CHECK ((outcome = 'PENDING') = (processed_at IS NULL))
);
CREATE INDEX ix_payment_webhook_events_attempt ON payment_webhook_events (payment_attempt_id);
CREATE INDEX ix_payment_webhook_events_pending ON payment_webhook_events (received_at) WHERE outcome = 'PENDING';

-- đơn mua sản phẩm: snapshot bất biến tại thời điểm thanh toán xác thực
CREATE TABLE orders (
    id                     uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    buyer_id               uuid NOT NULL REFERENCES users (id),
    seller_id              uuid NOT NULL REFERENCES seller_profiles (user_id),
    product_id             uuid NOT NULL REFERENCES products (id),
    product_version_id     uuid NOT NULL REFERENCES product_versions (id),
    payment_attempt_id     uuid NOT NULL REFERENCES payment_attempts (id),
    title_snapshot         varchar(200) NOT NULL,
    price_snapshot         bigint NOT NULL,
    fee_bps                integer NOT NULL,
    fee_amount             bigint NOT NULL,
    seller_net             bigint NOT NULL,
    currency               char(3) NOT NULL DEFAULT 'VND',
    license_type           varchar(20) NOT NULL,
    license_terms_snapshot text NOT NULL,
    status                 varchar(20) NOT NULL DEFAULT 'ACTIVE',
    created_at             timestamptz NOT NULL DEFAULT now(),
    updated_at             timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT uq_orders_payment_attempt UNIQUE (payment_attempt_id),
    CONSTRAINT ck_orders_parties CHECK (buyer_id <> seller_id),
    CONSTRAINT ck_orders_amounts CHECK (price_snapshot > 0 AND fee_amount >= 0 AND fee_amount <= price_snapshot
                                        AND seller_net = price_snapshot - fee_amount),
    CONSTRAINT ck_orders_fee_bps CHECK (fee_bps BETWEEN 0 AND 10000),
    CONSTRAINT ck_orders_currency CHECK (currency = 'VND'),
    CONSTRAINT ck_orders_license CHECK (license_type IN ('PERSONAL','COMMERCIAL')),
    CONSTRAINT ck_orders_status CHECK (status IN ('ACTIVE','COMPLETED','REFUNDED'))
);
CREATE INDEX ix_orders_buyer ON orders (buyer_id, created_at DESC);
CREATE INDEX ix_orders_seller ON orders (seller_id, created_at DESC);
CREATE INDEX ix_orders_product ON orders (product_id);

CREATE TABLE order_licenses (
    id             uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    order_id       uuid NOT NULL REFERENCES orders (id),
    license_key    varchar(40) NOT NULL,
    status         varchar(10) NOT NULL DEFAULT 'ACTIVE',
    revoked_at     timestamptz,
    revoked_reason varchar(500),
    created_at     timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT uq_order_licenses_order UNIQUE (order_id),
    CONSTRAINT uq_order_licenses_key UNIQUE (license_key),
    CONSTRAINT ck_order_licenses_status CHECK (status IN ('ACTIVE','REVOKED')),
    CONSTRAINT ck_order_licenses_revoked CHECK ((status = 'REVOKED') = (revoked_at IS NOT NULL AND revoked_reason IS NOT NULL))
);

-- =============================================================================
-- E. Escrow & Ledger   (REVIEW THỦ CÔNG)
-- =============================================================================
-- "Khoản được giữ" chung cho order sản phẩm và milestone
CREATE TABLE escrow_holds (
    id           uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    source_type  varchar(10) NOT NULL,
    order_id     uuid REFERENCES orders (id),
    milestone_id uuid REFERENCES milestones (id),
    buyer_id     uuid NOT NULL REFERENCES users (id),
    seller_id    uuid NOT NULL REFERENCES seller_profiles (user_id),
    amount       bigint NOT NULL,
    fee_amount   bigint NOT NULL,
    currency     char(3) NOT NULL DEFAULT 'VND',
    status       varchar(20) NOT NULL DEFAULT 'HOLDING',
    hold_hours   integer NOT NULL,             -- chụp policy lúc bắt đầu giữ
    held_at      timestamptz NOT NULL DEFAULT now(),
    expires_at   timestamptz NOT NULL,         -- lưu cứng, không tính lại khi đổi config
    released_at  timestamptz,
    created_at   timestamptz NOT NULL DEFAULT now(),
    updated_at   timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT ck_escrow_holds_source CHECK (
        (source_type = 'ORDER' AND order_id IS NOT NULL AND milestone_id IS NULL) OR
        (source_type = 'MILESTONE' AND milestone_id IS NOT NULL AND order_id IS NULL)),
    CONSTRAINT ck_escrow_holds_source_type CHECK (source_type IN ('ORDER','MILESTONE')),
    CONSTRAINT ck_escrow_holds_parties CHECK (buyer_id <> seller_id),
    CONSTRAINT ck_escrow_holds_amounts CHECK (amount > 0 AND fee_amount >= 0 AND fee_amount <= amount),
    CONSTRAINT ck_escrow_holds_currency CHECK (currency = 'VND'),
    CONSTRAINT ck_escrow_holds_status CHECK (status IN ('HOLDING','DISPUTED','RELEASED','REFUND_PENDING','REFUNDED','CANCELLED')),
    CONSTRAINT ck_escrow_holds_hours CHECK (hold_hours > 0),
    CONSTRAINT ck_escrow_holds_expiry CHECK (expires_at > held_at),
    CONSTRAINT ck_escrow_holds_released CHECK ((status = 'RELEASED') = (released_at IS NOT NULL))
);
CREATE UNIQUE INDEX ux_escrow_holds_order ON escrow_holds (order_id) WHERE order_id IS NOT NULL;
CREATE UNIQUE INDEX ux_escrow_holds_milestone ON escrow_holds (milestone_id) WHERE milestone_id IS NOT NULL;
CREATE INDEX ix_escrow_holds_due ON escrow_holds (expires_at, id) WHERE status = 'HOLDING';
CREATE INDEX ix_escrow_holds_seller ON escrow_holds (seller_id, status);
CREATE INDEX ix_escrow_holds_buyer ON escrow_holds (buyer_id);

CREATE TABLE escrow_transitions (
    id              uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    hold_id         uuid NOT NULL REFERENCES escrow_holds (id),
    from_status     varchar(20),
    to_status       varchar(20) NOT NULL,
    actor_type      varchar(10) NOT NULL,
    actor_id        uuid REFERENCES users (id),
    reason          varchar(1000),
    idempotency_key varchar(100) NOT NULL,
    created_at      timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT uq_escrow_transitions_idem UNIQUE (idempotency_key),
    CONSTRAINT ck_escrow_transitions_from CHECK (from_status IN ('HOLDING','DISPUTED','RELEASED','REFUND_PENDING','REFUNDED','CANCELLED')),
    CONSTRAINT ck_escrow_transitions_to CHECK (to_status IN ('HOLDING','DISPUTED','RELEASED','REFUND_PENDING','REFUNDED','CANCELLED')),
    CONSTRAINT ck_escrow_transitions_actor CHECK (actor_type IN ('BUYER','SELLER','ADMIN','SYSTEM')),
    CONSTRAINT ck_escrow_transitions_actor_id CHECK (actor_type = 'SYSTEM' OR actor_id IS NOT NULL)
);
CREATE INDEX ix_escrow_transitions_hold ON escrow_transitions (hold_id, created_at);

CREATE TABLE ledger_accounts (
    id            uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    account_type  varchar(30) NOT NULL,
    owner_user_id uuid REFERENCES users (id),
    currency      char(3) NOT NULL DEFAULT 'VND',
    created_at    timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT uq_ledger_accounts UNIQUE NULLS NOT DISTINCT (account_type, owner_user_id, currency),
    CONSTRAINT ck_ledger_accounts_type CHECK (account_type IN ('PSP_CLEARING','PLATFORM_ESCROW','PLATFORM_FEE_REVENUE','REFUND_PAYABLE','SELLER_BALANCE')),
    CONSTRAINT ck_ledger_accounts_owner CHECK ((account_type = 'SELLER_BALANCE') = (owner_user_id IS NOT NULL)),
    CONSTRAINT ck_ledger_accounts_currency CHECK (currency = 'VND')
);

CREATE TABLE refunds (
    id                 uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    escrow_hold_id     uuid NOT NULL REFERENCES escrow_holds (id),
    dispute_id         uuid,           -- FK thêm sau disputes
    amount             bigint NOT NULL,
    currency           char(3) NOT NULL DEFAULT 'VND',
    reason             varchar(1000) NOT NULL,
    status             varchar(10) NOT NULL DEFAULT 'PENDING',
    external_reference varchar(200),   -- tham chiếu hoàn tiền bên ngoài (giả lập trong capstone)
    requested_by       uuid REFERENCES users (id),
    confirmed_by       uuid REFERENCES users (id),
    confirmed_at       timestamptz,
    created_at         timestamptz NOT NULL DEFAULT now(),
    updated_at         timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT uq_refunds_hold UNIQUE (escrow_hold_id),   -- không chia tiền một phần
    CONSTRAINT ck_refunds_amount CHECK (amount > 0),
    CONSTRAINT ck_refunds_currency CHECK (currency = 'VND'),
    CONSTRAINT ck_refunds_status CHECK (status IN ('PENDING','COMPLETED')),
    CONSTRAINT ck_refunds_completed CHECK (
        (status = 'COMPLETED') = (external_reference IS NOT NULL AND confirmed_by IS NOT NULL AND confirmed_at IS NOT NULL))
);

CREATE TABLE ledger_transactions (
    id              uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    tx_type         varchar(30) NOT NULL,
    escrow_hold_id  uuid REFERENCES escrow_holds (id),
    refund_id       uuid REFERENCES refunds (id),
    idempotency_key varchar(100) NOT NULL,
    description     varchar(500),
    created_at      timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT uq_ledger_transactions_idem UNIQUE (idempotency_key),
    CONSTRAINT ck_ledger_transactions_type CHECK (tx_type IN ('PAYMENT_CAPTURED','ESCROW_RELEASED','REFUND_REQUESTED','REFUND_COMPLETED')),
    CONSTRAINT ck_ledger_transactions_refund CHECK (tx_type NOT IN ('REFUND_REQUESTED','REFUND_COMPLETED') OR refund_id IS NOT NULL)
);
CREATE INDEX ix_ledger_transactions_hold ON ledger_transactions (escrow_hold_id);

CREATE TABLE ledger_entries (
    id             uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    transaction_id uuid NOT NULL REFERENCES ledger_transactions (id),
    account_id     uuid NOT NULL REFERENCES ledger_accounts (id),
    amount         bigint NOT NULL,           -- có dấu; tổng theo transaction = 0
    currency       char(3) NOT NULL DEFAULT 'VND',
    created_at     timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT ck_ledger_entries_amount CHECK (amount <> 0),   -- phí 0 không sinh dòng
    CONSTRAINT ck_ledger_entries_currency CHECK (currency = 'VND')
);
CREATE INDEX ix_ledger_entries_tx ON ledger_entries (transaction_id);
CREATE INDEX ix_ledger_entries_account ON ledger_entries (account_id, created_at);

-- Bút toán kép: kiểm tổng = 0 lúc COMMIT
CREATE FUNCTION fn_ledger_balanced() RETURNS trigger LANGUAGE plpgsql
SET search_path FROM CURRENT AS $$
DECLARE
    total bigint;
BEGIN
    SELECT coalesce(sum(amount), 0) INTO total FROM ledger_entries WHERE transaction_id = NEW.transaction_id;
    IF total <> 0 THEN
        RAISE EXCEPTION 'Ledger transaction % is unbalanced (sum = %)', NEW.transaction_id, total USING ERRCODE = '23514';
    END IF;
    RETURN NULL;
END $$;

CREATE CONSTRAINT TRIGGER trg_ledger_entries_balanced AFTER INSERT ON ledger_entries
    DEFERRABLE INITIALLY DEFERRED FOR EACH ROW EXECUTE FUNCTION fn_ledger_balanced();

-- Số dư nội bộ của seller (bảng chiếu từ ledger, khoá hàng khi release)
CREATE TABLE seller_balances (
    seller_id  uuid PRIMARY KEY REFERENCES seller_profiles (user_id),
    available  bigint NOT NULL DEFAULT 0,
    currency   char(3) NOT NULL DEFAULT 'VND',
    updated_at timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT ck_seller_balances_available CHECK (available >= 0),
    CONSTRAINT ck_seller_balances_currency CHECK (currency = 'VND')
);

-- =============================================================================
-- F. Disputes   (REVIEW THỦ CÔNG)
-- =============================================================================
CREATE TABLE disputes (
    id              uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    escrow_hold_id  uuid NOT NULL REFERENCES escrow_holds (id),
    opened_by       uuid NOT NULL REFERENCES users (id),
    reason_code     varchar(30) NOT NULL,
    description     text NOT NULL,
    status          varchar(20) NOT NULL DEFAULT 'OPEN',
    decided_by      uuid REFERENCES users (id),
    decided_at      timestamptz,
    decision_reason text,
    created_at      timestamptz NOT NULL DEFAULT now(),
    updated_at      timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT ck_disputes_reason CHECK (reason_code IN ('MISSING_FILES','CORRUPTED_FILES','MALWARE','NOT_AS_DESCRIBED','CRITERIA_NOT_MET')),
    CONSTRAINT ck_disputes_description CHECK (btrim(description) <> ''),
    CONSTRAINT ck_disputes_status CHECK (status IN ('OPEN','UNDER_REVIEW','RESOLVED_RELEASE','RESOLVED_REFUND')),
    CONSTRAINT ck_disputes_decided CHECK (
        (status IN ('RESOLVED_RELEASE','RESOLVED_REFUND')) = (decided_by IS NOT NULL AND decided_at IS NOT NULL AND decision_reason IS NOT NULL))
);
CREATE UNIQUE INDEX ux_disputes_open_hold ON disputes (escrow_hold_id) WHERE status IN ('OPEN','UNDER_REVIEW');
CREATE INDEX ix_disputes_queue ON disputes (created_at, id) WHERE status IN ('OPEN','UNDER_REVIEW');

ALTER TABLE refunds ADD CONSTRAINT fk_refunds_dispute FOREIGN KEY (dispute_id) REFERENCES disputes (id);

CREATE TABLE dispute_messages (
    id         uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    dispute_id uuid NOT NULL REFERENCES disputes (id),
    sender_id  uuid NOT NULL REFERENCES users (id),
    kind       varchar(10) NOT NULL DEFAULT 'MESSAGE',
    body       text NOT NULL,
    created_at timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT ck_dispute_messages_kind CHECK (kind IN ('MESSAGE','DECISION')),
    CONSTRAINT ck_dispute_messages_body CHECK (btrim(body) <> '' AND char_length(body) <= 4000)
);
CREATE INDEX ix_dispute_messages_dispute ON dispute_messages (dispute_id, created_at);

CREATE TABLE dispute_evidences (
    id           uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    dispute_id   uuid NOT NULL REFERENCES disputes (id),
    uploaded_by  uuid NOT NULL REFERENCES users (id),
    storage_key  text NOT NULL,
    content_type varchar(20) NOT NULL,
    size_bytes   bigint NOT NULL,
    sha256       char(64) NOT NULL,
    created_at   timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT ck_dispute_evidences_type CHECK (content_type IN ('image/jpeg','image/png','image/webp')),
    CONSTRAINT ck_dispute_evidences_size CHECK (size_bytes BETWEEN 1 AND 10485760),
    CONSTRAINT ck_dispute_evidences_sha256 CHECK (sha256 ~ '^[0-9a-f]{64}$')
);
CREATE INDEX ix_dispute_evidences_dispute ON dispute_evidences (dispute_id);

-- =============================================================================
-- G. Custom Requests (phần còn lại)
-- =============================================================================
CREATE TABLE milestone_deliveries (
    id           uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    milestone_id uuid NOT NULL REFERENCES milestones (id),
    delivered_by uuid NOT NULL REFERENCES users (id),
    note         varchar(4000),
    created_at   timestamptz NOT NULL DEFAULT now()
);
CREATE INDEX ix_milestone_deliveries_milestone ON milestone_deliveries (milestone_id, created_at DESC);

CREATE TABLE milestone_delivery_files (
    delivery_id uuid NOT NULL REFERENCES milestone_deliveries (id),
    file_id     uuid NOT NULL REFERENCES stored_files (id),
    PRIMARY KEY (delivery_id, file_id)
);
CREATE INDEX ix_milestone_delivery_files_file ON milestone_delivery_files (file_id);

CREATE TABLE milestone_revision_requests (
    id           uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    milestone_id uuid NOT NULL REFERENCES milestones (id),
    requested_by uuid NOT NULL REFERENCES users (id),
    note         varchar(4000) NOT NULL,
    created_at   timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT ck_milestone_revision_requests_note CHECK (btrim(note) <> '')
);
CREATE INDEX ix_milestone_revision_requests_milestone ON milestone_revision_requests (milestone_id);

CREATE TABLE contract_change_requests (
    id           uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    contract_id  uuid NOT NULL REFERENCES contracts (id),
    requested_by uuid NOT NULL REFERENCES users (id),
    description  text NOT NULL,
    status       varchar(10) NOT NULL DEFAULT 'PENDING',
    responded_at timestamptz,
    created_at   timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT ck_contract_change_requests_status CHECK (status IN ('PENDING','ACCEPTED','REJECTED')),
    CONSTRAINT ck_contract_change_requests_responded CHECK ((status = 'PENDING') = (responded_at IS NULL))
);
CREATE INDEX ix_contract_change_requests_contract ON contract_change_requests (contract_id);

-- =============================================================================
-- H. Chat & Notifications
-- =============================================================================
CREATE TABLE conversations (
    id           uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    context_type varchar(10) NOT NULL,
    product_id   uuid REFERENCES products (id),
    order_id     uuid REFERENCES orders (id),
    contract_id  uuid REFERENCES contracts (id),
    request_id   uuid REFERENCES custom_requests (id),
    created_at   timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT ck_conversations_context CHECK (context_type IN ('PRODUCT','ORDER','CONTRACT','REQUEST')),
    CONSTRAINT ck_conversations_ref CHECK (num_nonnulls(product_id, order_id, contract_id, request_id) = 1 AND (
        (context_type = 'PRODUCT' AND product_id IS NOT NULL) OR
        (context_type = 'ORDER' AND order_id IS NOT NULL) OR
        (context_type = 'CONTRACT' AND contract_id IS NOT NULL) OR
        (context_type = 'REQUEST' AND request_id IS NOT NULL)))
);
CREATE UNIQUE INDEX ux_conversations_order ON conversations (order_id) WHERE order_id IS NOT NULL;
CREATE UNIQUE INDEX ux_conversations_contract ON conversations (contract_id) WHERE contract_id IS NOT NULL;
CREATE INDEX ix_conversations_product ON conversations (product_id) WHERE product_id IS NOT NULL;
CREATE INDEX ix_conversations_request ON conversations (request_id) WHERE request_id IS NOT NULL;

CREATE TABLE conversation_participants (
    conversation_id uuid NOT NULL REFERENCES conversations (id) ON DELETE CASCADE,
    user_id         uuid NOT NULL REFERENCES users (id),
    last_read_at    timestamptz,
    joined_at       timestamptz NOT NULL DEFAULT now(),
    PRIMARY KEY (conversation_id, user_id)
);
CREATE INDEX ix_conversation_participants_user ON conversation_participants (user_id);

CREATE TABLE messages (
    id              uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    conversation_id uuid NOT NULL REFERENCES conversations (id),
    sender_id       uuid NOT NULL REFERENCES users (id),
    body            text NOT NULL,
    is_hidden       boolean NOT NULL DEFAULT false,
    edited_at       timestamptz,
    created_at      timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT ck_messages_body CHECK (char_length(body) <= 4000)
);
CREATE INDEX ix_messages_conversation ON messages (conversation_id, created_at, id);
CREATE INDEX ix_messages_sender ON messages (sender_id);

CREATE TABLE message_attachments (
    id            uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    message_id    uuid NOT NULL REFERENCES messages (id) ON DELETE CASCADE,
    storage_key   text NOT NULL,
    content_type  varchar(20) NOT NULL,
    size_bytes    bigint NOT NULL,
    original_name varchar(255) NOT NULL,
    position      integer NOT NULL DEFAULT 0,
    created_at    timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT uq_message_attachments_position UNIQUE (message_id, position),
    CONSTRAINT ck_message_attachments_type CHECK (content_type IN ('image/jpeg','image/png','image/webp')),
    CONSTRAINT ck_message_attachments_size CHECK (size_bytes BETWEEN 1 AND 5242880),
    CONSTRAINT ck_message_attachments_position CHECK (position BETWEEN 0 AND 3)
);

CREATE TABLE notifications (
    id         uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id    uuid NOT NULL REFERENCES users (id) ON DELETE CASCADE,
    type       varchar(50) NOT NULL,
    title      varchar(200) NOT NULL,
    body       text NOT NULL,
    data       jsonb,
    read_at    timestamptz,
    created_at timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT ck_notifications_type CHECK (type ~ '^[A-Z][A-Z0-9_]*$'),
    CONSTRAINT ck_notifications_title CHECK (btrim(title) <> '')
);
CREATE INDEX ix_notifications_user ON notifications (user_id, created_at DESC);
CREATE INDEX ix_notifications_unread ON notifications (user_id, created_at DESC) WHERE read_at IS NULL;

-- =============================================================================
-- I. Audit, Delivery log, Moderation
-- =============================================================================
CREATE TABLE audit_events (
    id              uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    actor_id        uuid REFERENCES users (id),
    actor_role      varchar(10),
    action          varchar(64) NOT NULL,
    entity_type     varchar(50) NOT NULL,
    entity_id       varchar(64),
    ip_enc          bytea,
    data            jsonb,
    retention_until timestamptz,
    created_at      timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT ck_audit_events_actor_role CHECK (actor_role IN ('BUYER','SELLER','ADMIN','SYSTEM')),
    CONSTRAINT ck_audit_events_action CHECK (action ~ '^[A-Z][A-Z0-9_.]*$')
);
CREATE INDEX ix_audit_events_entity ON audit_events (entity_type, entity_id, created_at DESC);
CREATE INDEX ix_audit_events_actor ON audit_events (actor_id, created_at DESC);
CREATE INDEX ix_audit_events_created ON audit_events (created_at DESC);

CREATE TABLE download_events (
    id           uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    order_id     uuid REFERENCES orders (id),
    milestone_id uuid REFERENCES milestones (id),
    file_id      uuid NOT NULL REFERENCES stored_files (id),
    file_sha256  char(64) NOT NULL,
    user_id      uuid NOT NULL REFERENCES users (id),
    ip_enc       bytea,
    user_agent   varchar(512),
    created_at   timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT ck_download_events_source CHECK (num_nonnulls(order_id, milestone_id) = 1),
    CONSTRAINT ck_download_events_sha256 CHECK (file_sha256 ~ '^[0-9a-f]{64}$')
);
CREATE INDEX ix_download_events_order ON download_events (order_id, created_at DESC) WHERE order_id IS NOT NULL;
CREATE INDEX ix_download_events_milestone ON download_events (milestone_id, created_at DESC) WHERE milestone_id IS NOT NULL;
CREATE INDEX ix_download_events_user ON download_events (user_id, created_at DESC);

CREATE TABLE reports (
    id          uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    reporter_id uuid NOT NULL REFERENCES users (id),
    target_type varchar(10) NOT NULL,
    target_id   uuid NOT NULL,
    reason      varchar(1000) NOT NULL,
    status      varchar(20) NOT NULL DEFAULT 'OPEN',
    created_at  timestamptz NOT NULL DEFAULT now(),
    updated_at  timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT ck_reports_target CHECK (target_type IN ('PRODUCT','REVIEW','MESSAGE','COMMENT')),
    CONSTRAINT ck_reports_reason CHECK (btrim(reason) <> ''),
    CONSTRAINT ck_reports_status CHECK (status IN ('OPEN','IN_REVIEW','RESOLVED','DISMISSED'))
);
CREATE INDEX ix_reports_target ON reports (target_type, target_id);
CREATE INDEX ix_reports_open ON reports (created_at) WHERE status IN ('OPEN','IN_REVIEW');
CREATE UNIQUE INDEX ux_reports_open_per_reporter ON reports (reporter_id, target_type, target_id) WHERE status IN ('OPEN','IN_REVIEW');

CREATE TABLE moderation_cases (
    id                uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    target_type       varchar(10) NOT NULL,
    target_id         uuid NOT NULL,
    source            varchar(10) NOT NULL,
    report_id         uuid REFERENCES reports (id),
    rule_code         varchar(50),
    status            varchar(10) NOT NULL DEFAULT 'OPEN',
    assigned_admin_id uuid REFERENCES users (id),
    closed_at         timestamptz,
    created_at        timestamptz NOT NULL DEFAULT now(),
    updated_at        timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT ck_moderation_cases_target CHECK (target_type IN ('PRODUCT','REVIEW','MESSAGE','COMMENT')),
    CONSTRAINT ck_moderation_cases_source CHECK (
        (source = 'REPORT' AND report_id IS NOT NULL) OR (source = 'AUTO_RULE' AND rule_code IS NOT NULL)),
    CONSTRAINT ck_moderation_cases_status CHECK (status IN ('OPEN','IN_REVIEW','CLOSED')),
    CONSTRAINT ck_moderation_cases_closed CHECK ((status = 'CLOSED') = (closed_at IS NOT NULL))
);
CREATE INDEX ix_moderation_cases_queue ON moderation_cases (created_at) WHERE status <> 'CLOSED';
CREATE INDEX ix_moderation_cases_target ON moderation_cases (target_type, target_id);

CREATE TABLE moderation_decisions (
    id         uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    case_id    uuid NOT NULL REFERENCES moderation_cases (id),
    admin_id   uuid NOT NULL REFERENCES users (id),
    action     varchar(20) NOT NULL,
    reason     varchar(2000) NOT NULL,
    created_at timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT ck_moderation_decisions_action CHECK (action IN ('NO_ACTION','WARN','HIDE_CONTENT','SUSPEND_LISTING','SUSPEND_SELLER','BAN_USER')),
    CONSTRAINT ck_moderation_decisions_reason CHECK (btrim(reason) <> '')
);
CREATE INDEX ix_moderation_decisions_case ON moderation_decisions (case_id, created_at);

CREATE TABLE moderation_appeals (
    id              uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    case_id         uuid NOT NULL REFERENCES moderation_cases (id),
    appellant_id    uuid NOT NULL REFERENCES users (id),
    content         text NOT NULL,
    status          varchar(10) NOT NULL DEFAULT 'PENDING',
    resolved_by     uuid REFERENCES users (id),
    resolved_at     timestamptz,
    resolution_note varchar(2000),
    created_at      timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT ck_moderation_appeals_status CHECK (status IN ('PENDING','ACCEPTED','REJECTED')),
    CONSTRAINT ck_moderation_appeals_resolved CHECK ((status = 'PENDING') = (resolved_at IS NULL)),
    CONSTRAINT ck_moderation_appeals_resolver CHECK (status = 'PENDING' OR resolved_by IS NOT NULL)
);
CREATE UNIQUE INDEX ux_moderation_appeals_pending ON moderation_appeals (case_id) WHERE status = 'PENDING';

-- =============================================================================
-- J. AI
-- =============================================================================
CREATE TABLE ai_request_drafts (
    id            uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    buyer_id      uuid NOT NULL REFERENCES users (id),
    input_masked  text NOT NULL,     -- đã mask email/SĐT/số giống thẻ trước khi gửi AI
    output        jsonb NOT NULL,
    provider      varchar(50) NOT NULL,
    model         varchar(100) NOT NULL,
    created_at    timestamptz NOT NULL DEFAULT now()
);
CREATE INDEX ix_ai_request_drafts_buyer ON ai_request_drafts (buyer_id, created_at DESC);

ALTER TABLE custom_requests ADD CONSTRAINT fk_custom_requests_ai_draft FOREIGN KEY (ai_draft_id) REFERENCES ai_request_drafts (id);

CREATE TABLE kb_documents (
    id           uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    title        varchar(200) NOT NULL,
    source_url   varchar(2048),
    body         text NOT NULL,
    is_published boolean NOT NULL DEFAULT false,
    created_at   timestamptz NOT NULL DEFAULT now(),
    updated_at   timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE kb_chunks (
    id          uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    document_id uuid NOT NULL REFERENCES kb_documents (id) ON DELETE CASCADE,
    chunk_no    integer NOT NULL,
    content     text NOT NULL,
    model       varchar(100) NOT NULL,
    embedding   public.vector(1536) NOT NULL,
    created_at  timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT uq_kb_chunks_chunk UNIQUE (document_id, model, chunk_no),
    CONSTRAINT ck_kb_chunks_chunk CHECK (chunk_no >= 0)
);
CREATE INDEX ix_kb_chunks_hnsw ON kb_chunks USING hnsw (embedding public.vector_cosine_ops);

CREATE TABLE ai_call_logs (
    id                uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    feature           varchar(20) NOT NULL,
    user_id           uuid REFERENCES users (id),
    provider          varchar(50) NOT NULL,
    model             varchar(100) NOT NULL,
    prompt_tokens     integer,
    completion_tokens integer,
    latency_ms        integer NOT NULL,
    status            varchar(10) NOT NULL,
    error             varchar(1000),
    created_at        timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT ck_ai_call_logs_feature CHECK (feature IN ('REQUEST_ASSISTANT','HYBRID_SEARCH','CHATBOT','EMBEDDING')),
    CONSTRAINT ck_ai_call_logs_status CHECK (status IN ('SUCCESS','ERROR','TIMEOUT','REFUSED')),
    CONSTRAINT ck_ai_call_logs_numbers CHECK (latency_ms >= 0 AND coalesce(prompt_tokens, 0) >= 0 AND coalesce(completion_tokens, 0) >= 0)
);
CREATE INDEX ix_ai_call_logs_created ON ai_call_logs (created_at DESC);
CREATE INDEX ix_ai_call_logs_user ON ai_call_logs (user_id, created_at DESC);

-- =============================================================================
-- K. Administration
-- =============================================================================
CREATE TABLE platform_settings (
    key         varchar(64) PRIMARY KEY,
    value       text NOT NULL,
    value_type  varchar(10) NOT NULL DEFAULT 'TEXT',
    description varchar(500),
    updated_by  uuid REFERENCES users (id),
    updated_at  timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT ck_platform_settings_key CHECK (key ~ '^[A-Z][A-Z0-9_]*$'),
    CONSTRAINT ck_platform_settings_type CHECK (value_type IN ('TEXT','NUMBER','BOOLEAN')),
    CONSTRAINT ck_platform_settings_value CHECK (
        value_type = 'TEXT' OR
        (value_type = 'NUMBER' AND value ~ '^-?[0-9]+$') OR
        (value_type = 'BOOLEAN' AND value IN ('TRUE','FALSE')))
);

-- =============================================================================
-- L. Ngoài §3.5 — giữ theo quyết định D6 (cần báo GVHD)
-- =============================================================================
CREATE TABLE support_tickets (
    id                uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    code              varchar(20) NOT NULL,
    requester_id      uuid NOT NULL REFERENCES users (id),
    category          varchar(20) NOT NULL,
    priority          varchar(10) NOT NULL DEFAULT 'NORMAL',
    status            varchar(10) NOT NULL DEFAULT 'OPEN',
    subject           varchar(150) NOT NULL,
    order_id          uuid REFERENCES orders (id),
    product_id        uuid REFERENCES products (id),
    assigned_admin_id uuid REFERENCES users (id),
    closed_at         timestamptz,
    created_at        timestamptz NOT NULL DEFAULT now(),
    updated_at        timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT uq_support_tickets_code UNIQUE (code),
    CONSTRAINT ck_support_tickets_code CHECK (code ~ '^TCK-[0-9]{6,}$'),
    CONSTRAINT ck_support_tickets_category CHECK (category IN ('TECHNICAL','BILLING','ACCOUNT','PRODUCT','OTHER')),
    CONSTRAINT ck_support_tickets_priority CHECK (priority IN ('LOW','NORMAL','HIGH','URGENT')),
    CONSTRAINT ck_support_tickets_status CHECK (status IN ('OPEN','PENDING','RESOLVED','CLOSED')),
    CONSTRAINT ck_support_tickets_closed CHECK ((status = 'CLOSED') = (closed_at IS NOT NULL)),
    CONSTRAINT ck_support_tickets_subject CHECK (char_length(btrim(subject)) >= 5)
);
CREATE INDEX ix_support_tickets_requester ON support_tickets (requester_id, created_at DESC);
CREATE INDEX ix_support_tickets_queue ON support_tickets (status, priority, created_at DESC);

CREATE TABLE support_ticket_messages (
    id         uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    ticket_id  uuid NOT NULL REFERENCES support_tickets (id),
    author_id  uuid NOT NULL REFERENCES users (id),
    body       text NOT NULL,
    is_staff   boolean NOT NULL DEFAULT false,
    created_at timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT ck_support_ticket_messages_body CHECK (btrim(body) <> '' AND char_length(body) <= 4000)
);
CREATE INDEX ix_support_ticket_messages_ticket ON support_ticket_messages (ticket_id, created_at);

CREATE TABLE support_ticket_attachments (
    id            uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    message_id    uuid NOT NULL REFERENCES support_ticket_messages (id) ON DELETE CASCADE,
    storage_key   text NOT NULL,
    content_type  varchar(20) NOT NULL,
    size_bytes    bigint NOT NULL,
    original_name varchar(255) NOT NULL,
    position      integer NOT NULL DEFAULT 0,
    created_at    timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT uq_support_ticket_attachments_position UNIQUE (message_id, position),
    CONSTRAINT ck_support_ticket_attachments_type CHECK (content_type IN ('image/jpeg','image/png','image/webp')),
    CONSTRAINT ck_support_ticket_attachments_size CHECK (size_bytes BETWEEN 1 AND 5242880),
    CONSTRAINT ck_support_ticket_attachments_position CHECK (position BETWEEN 0 AND 3)
);

CREATE TABLE wishlist_items (
    user_id    uuid NOT NULL REFERENCES users (id) ON DELETE CASCADE,
    product_id uuid NOT NULL REFERENCES products (id) ON DELETE CASCADE,
    created_at timestamptz NOT NULL DEFAULT now(),
    PRIMARY KEY (user_id, product_id)
);
CREATE INDEX ix_wishlist_items_product ON wishlist_items (product_id);

CREATE TABLE product_comments (
    id              uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    product_id      uuid NOT NULL REFERENCES products (id),
    author_id       uuid NOT NULL REFERENCES users (id),
    parent_id       uuid REFERENCES product_comments (id),
    body            text NOT NULL,
    is_seller_reply boolean NOT NULL DEFAULT false,
    is_hidden       boolean NOT NULL DEFAULT false,
    hidden_reason   varchar(500),
    hidden_by       uuid REFERENCES users (id),
    hidden_at       timestamptz,
    created_at      timestamptz NOT NULL DEFAULT now(),
    updated_at      timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT ck_product_comments_body CHECK (char_length(btrim(body)) BETWEEN 2 AND 2000),
    CONSTRAINT ck_product_comments_parent CHECK (parent_id IS NULL OR parent_id <> id),
    CONSTRAINT ck_product_comments_seller_reply CHECK (NOT is_seller_reply OR parent_id IS NOT NULL),
    CONSTRAINT ck_product_comments_hidden CHECK (
        (is_hidden AND hidden_reason IS NOT NULL AND hidden_by IS NOT NULL AND hidden_at IS NOT NULL) OR
        (NOT is_hidden AND hidden_reason IS NULL AND hidden_by IS NULL AND hidden_at IS NULL))
);
CREATE INDEX ix_product_comments_product ON product_comments (product_id, created_at DESC) WHERE parent_id IS NULL;
CREATE INDEX ix_product_comments_parent ON product_comments (parent_id, created_at) WHERE parent_id IS NOT NULL;

CREATE TABLE product_page_views (
    product_id    uuid NOT NULL REFERENCES products (id) ON DELETE CASCADE,
    view_date     date NOT NULL,
    visitor_hash  char(64) NOT NULL,
    first_seen_at timestamptz NOT NULL DEFAULT now(),
    PRIMARY KEY (product_id, view_date, visitor_hash),
    CONSTRAINT ck_product_page_views_hash CHECK (visitor_hash ~ '^[0-9a-f]{64}$')
);
CREATE INDEX ix_product_page_views_date ON product_page_views (view_date, product_id);

CREATE TABLE seller_notification_preferences (
    user_id              uuid PRIMARY KEY REFERENCES seller_profiles (user_id) ON DELETE CASCADE,
    email_new_order      boolean NOT NULL DEFAULT true,
    email_dispute        boolean NOT NULL DEFAULT true,
    email_review         boolean NOT NULL DEFAULT true,
    email_question       boolean NOT NULL DEFAULT true,
    email_weekly_summary boolean NOT NULL DEFAULT false,
    updated_at           timestamptz NOT NULL DEFAULT now()
);

-- Reviews (đặt sau orders)
CREATE TABLE reviews (
    id                uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    order_id          uuid NOT NULL REFERENCES orders (id),
    rating            smallint NOT NULL,
    comment           varchar(2000),
    seller_reply      varchar(2000),
    seller_replied_at timestamptz,
    is_hidden         boolean NOT NULL DEFAULT false,
    hidden_reason     varchar(500),
    hidden_by         uuid REFERENCES users (id),
    hidden_at         timestamptz,
    created_at        timestamptz NOT NULL DEFAULT now(),
    updated_at        timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT uq_reviews_order UNIQUE (order_id),
    CONSTRAINT ck_reviews_rating CHECK (rating BETWEEN 1 AND 5),
    CONSTRAINT ck_reviews_reply CHECK ((seller_reply IS NULL) = (seller_replied_at IS NULL)),
    CONSTRAINT ck_reviews_hidden CHECK (
        (is_hidden AND hidden_reason IS NOT NULL AND hidden_by IS NOT NULL AND hidden_at IS NOT NULL) OR
        (NOT is_hidden AND hidden_reason IS NULL AND hidden_by IS NULL AND hidden_at IS NULL))
);
CREATE INDEX ix_reviews_visible ON reviews (created_at DESC) WHERE NOT is_hidden;

-- =============================================================================
-- Trigger
-- =============================================================================
-- updated_at tự cập nhật
DO $$
DECLARE t text;
BEGIN
    FOR t IN
        SELECT c.table_name FROM information_schema.columns c
        WHERE c.table_schema = current_schema() AND c.column_name = 'updated_at'
    LOOP
        EXECUTE format('CREATE TRIGGER trg_%s_touch BEFORE UPDATE ON %I FOR EACH ROW EXECUTE FUNCTION fn_touch_updated_at()', t, t);
    END LOOP;
END $$;

-- bảng append-only: chặn UPDATE / DELETE / TRUNCATE
DO $$
DECLARE t text;
BEGIN
    FOREACH t IN ARRAY ARRAY['ledger_transactions','ledger_entries','escrow_transitions','audit_events',
                             'download_events','file_scan_results','bid_revisions','moderation_decisions']
    LOOP
        EXECUTE format('CREATE TRIGGER trg_%s_append_only BEFORE UPDATE OR DELETE ON %I FOR EACH ROW EXECUTE FUNCTION fn_reject_mutation()', t, t);
        EXECUTE format('CREATE TRIGGER trg_%s_no_truncate BEFORE TRUNCATE ON %I FOR EACH STATEMENT EXECUTE FUNCTION fn_reject_mutation()', t, t);
    END LOOP;
END $$;

-- =============================================================================
-- Dữ liệu nền (không phải dữ liệu nghiệp vụ)
-- =============================================================================
INSERT INTO roles (name) VALUES ('BUYER'), ('SELLER'), ('ADMIN');

INSERT INTO ledger_accounts (account_type) VALUES
    ('PSP_CLEARING'), ('PLATFORM_ESCROW'), ('PLATFORM_FEE_REVENUE'), ('REFUND_PAYABLE');

INSERT INTO platform_settings (key, value, value_type, description) VALUES
    ('ESCROW_HOLD_HOURS',         '48',  'NUMBER', 'Thời gian giữ tiền mặc định (giờ); chụp vào escrow_holds lúc bắt đầu giữ'),
    ('PAYMENT_LINK_HOURS',        '24',  'NUMBER', 'Hạn link thanh toán (giờ)'),
    ('PLATFORM_FEE_BPS',          '1000','NUMBER', 'Phí nền tảng (basis points, 1000 = 10%) — CẦN CHỐT với nhóm/GVHD'),
    ('MILESTONE_REVISION_LIMIT',  '2',   'NUMBER', 'Số lần yêu cầu sửa mặc định mỗi milestone'),
    ('MILESTONE_REVISION_DAYS',   '3',   'NUMBER', 'Số ngày tối thiểu để giao lại sau mỗi yêu cầu sửa; due_at mới = max(due_at cũ, lúc yêu cầu + số ngày này)'),
    ('OTP_TTL_SECONDS',           '300', 'NUMBER', 'Hạn OTP'),
    ('OTP_RESEND_COOLDOWN_SECONDS','60', 'NUMBER', 'Thời gian chờ gửi lại OTP'),
    ('OTP_MAX_ATTEMPTS',          '5',   'NUMBER', 'Số lần nhập sai OTP tối đa'),
    ('DOWNLOAD_LINK_TTL_SECONDS', '300', 'NUMBER', 'Hạn presigned URL tải file'),
    ('AUDIT_IP_RETENTION_DAYS',   '180', 'NUMBER', 'Thời gian giữ IP mã hoá trong audit — CẦN CHỐT');
