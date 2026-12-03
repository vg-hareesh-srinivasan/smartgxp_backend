-- Reference DDL for PostgreSQL (Database: sgp-local, Schema: scheduler_manager)
CREATE SCHEMA IF NOT EXISTS scheduler_manager;

CREATE TABLE IF NOT EXISTS scheduler_manager.calendar (
    id                          BIGSERIAL PRIMARY KEY,
    tenant_id                   BIGINT NOT NULL,
    site_id                     BIGINT NOT NULL,
    name                        VARCHAR(50) NOT NULL,
    unique_id                   VARCHAR(50) NOT NULL UNIQUE,
    is_inherited                BOOLEAN NOT NULL DEFAULT FALSE,
    inherited_from_id           BIGINT NULL,
    description                 VARCHAR(250) NOT NULL DEFAULT '',
    year                        INTEGER NOT NULL,
    working_days                JSONB NOT NULL DEFAULT '[]'::jsonb,
    first_day_of_week           VARCHAR(20) NOT NULL DEFAULT 'Monday',
    start_time                  TIME NOT NULL,
    end_time                    TIME NOT NULL,
    is_alert_user               BOOLEAN NOT NULL DEFAULT FALSE,
    alert_recipient_id          JSONB NOT NULL DEFAULT '[]'::jsonb,
    alert_before_days           INTEGER NOT NULL DEFAULT 1,
    alert_frequency             INTEGER NOT NULL DEFAULT 2,
    is_approval_required        BOOLEAN NOT NULL DEFAULT FALSE,
    workflow_id                 BIGINT NULL,
    status_key                  VARCHAR(30) NOT NULL,
    comments                    TEXT NULL,
    is_revised                  BOOLEAN NOT NULL DEFAULT FALSE,
    revised_from_id             BIGINT NULL,
    version_no                  VARCHAR(16) NOT NULL DEFAULT '001',
    search_text                 TEXT NOT NULL DEFAULT '',
    created_on                  TIMESTAMPTZ NOT NULL,
    created_by                  BIGINT NOT NULL,
    modified_on                 TIMESTAMPTZ NOT NULL,
    modified_by                 BIGINT NOT NULL,
    revision_effective_type     VARCHAR(50) NULL,
    revision_effective_from     TIMESTAMPTZ NULL,
    is_revision_wip             BOOLEAN NOT NULL DEFAULT FALSE,
    workflow_status_key         VARCHAR(50) NULL,
    attachments                 JSONB NOT NULL DEFAULT '[]'::jsonb,
    version_no_length           INTEGER NOT NULL DEFAULT 3,
    draft_transfer_to_user_id   BIGINT NULL,
    draft_transfer_from_user_id BIGINT NULL,
    draft_transfer_alerted_on   TIMESTAMPTZ NULL,
    created_on_timezone_id      VARCHAR(64) NOT NULL DEFAULT 'Asia/Kolkata'
);

CREATE TABLE IF NOT EXISTS scheduler_manager.calendar_holiday (
    id                  BIGSERIAL PRIMARY KEY,
    calendar_id         BIGINT NOT NULL REFERENCES scheduler_manager.calendar(id) ON DELETE CASCADE,
    calendar_unique_id  VARCHAR(50) NOT NULL,
    holiday_date        VARCHAR(20) NOT NULL,
    holiday_name        VARCHAR(150) NOT NULL,
    holiday_type        VARCHAR(30) NOT NULL DEFAULT 'Public'
);
