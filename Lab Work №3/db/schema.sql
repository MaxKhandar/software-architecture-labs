-- Схема базы данных «Генератор ливрей FR Legends» (PostgreSQL 16).
-- Соответствует ER-диаграмме docs/db/erd.mmd. Выполняется при первом запуске контейнера postgres.

-- ---------- Пользователи и роли ----------
CREATE TABLE roles (
    id   smallint    PRIMARY KEY,
    code varchar(32) NOT NULL UNIQUE                    -- player, moderator
);

CREATE TABLE users (
    id            uuid         PRIMARY KEY,
    email         varchar(254) NOT NULL UNIQUE,
    password_hash varchar(255) NOT NULL,                -- Argon2id (NFR-05)
    display_name  varchar(50)  NOT NULL,
    ui_language   char(2)      NOT NULL DEFAULT 'ru' CHECK (ui_language IN ('ru', 'en')),
    is_active     boolean      NOT NULL DEFAULT false,  -- true после ввода кода из письма (FR-07)
    created_at    timestamptz  NOT NULL DEFAULT now()
);

-- Связь «многие ко многим»: у пользователя одна или несколько ролей.
CREATE TABLE user_roles (
    user_id uuid     NOT NULL REFERENCES users (id) ON DELETE CASCADE,
    role_id smallint NOT NULL REFERENCES roles (id),
    PRIMARY KEY (user_id, role_id)
);

-- Не больше одного действующего кода на пользователя (0..1): повторная отправка заменяет код.
CREATE TABLE activation_codes (
    user_id    uuid         PRIMARY KEY REFERENCES users (id) ON DELETE CASCADE,
    code_hash  varchar(255) NOT NULL,
    expires_at timestamptz  NOT NULL,                   -- +24 часа (FR-07)
    attempts   smallint     NOT NULL DEFAULT 0
);

-- ---------- Проекты и каталог ----------
CREATE TABLE car_models (
    id   smallint    PRIMARY KEY,
    name varchar(64) NOT NULL UNIQUE                    -- фильтр каталога по модели (FR-11)
);

CREATE TABLE projects (
    id                uuid         PRIMARY KEY,
    owner_id          uuid         NOT NULL REFERENCES users (id) ON DELETE CASCADE,
    car_model_id      smallint     NULL REFERENCES car_models (id),  -- пусто в режиме «элемент»
    title             varchar(80)  NOT NULL,
    mode              varchar(16)  NOT NULL CHECK (mode IN ('livery', 'element')),       -- FR-02
    livery_code       text         NOT NULL,            -- непрозрачная строка, формат знает только клиент (NFR-04)
    image_key         varchar(200) NOT NULL,            -- ключ объекта в MinIO
    preview_key       varchar(200) NULL,
    visibility        varchar(16)  NOT NULL DEFAULT 'private'
                                   CHECK (visibility IN ('private', 'published')),     -- FR-10
    published_at      timestamptz  NULL,
    hidden_at         timestamptz  NULL,                -- скрыта модератором (FR-15)
    rating_sum        integer      NOT NULL DEFAULT 0 CHECK (rating_sum >= 0),
    rating_count      integer      NOT NULL DEFAULT 0 CHECK (rating_count >= 0),
    entered_top100_at timestamptz  NULL,                -- первое попадание в топ-100 (FR-16)
    created_at        timestamptz  NOT NULL DEFAULT now(),
    CHECK (mode = 'element' OR car_model_id IS NOT NULL)
);

CREATE INDEX ix_projects_owner   ON projects (owner_id);
CREATE INDEX ix_projects_catalog ON projects (rating_count) WHERE visibility = 'published' AND hidden_at IS NULL;

-- Связь «многие ко многим» между пользователями и работами: кто какую работу оценил.
-- Первичный ключ из двух столбцов не даёт поставить вторую оценку (FR-13).
CREATE TABLE ratings (
    project_id uuid        NOT NULL REFERENCES projects (id) ON DELETE CASCADE,
    user_id    uuid        NOT NULL REFERENCES users (id) ON DELETE CASCADE,
    score      integer     NOT NULL CHECK (score BETWEEN 1 AND 5),
    created_at timestamptz NOT NULL,
    PRIMARY KEY (project_id, user_id)
);

-- ---------- Модерация ----------
CREATE TABLE hide_reasons (
    id       smallint     PRIMARY KEY,
    code     varchar(32)  NOT NULL UNIQUE,
    title_ru varchar(100) NOT NULL,                     -- текст причины в письме автору на двух языках
    title_en varchar(100) NOT NULL
);

CREATE TABLE moderation_actions (
    id           uuid         PRIMARY KEY,
    project_id   uuid         NOT NULL REFERENCES projects (id) ON DELETE CASCADE,
    moderator_id uuid         NOT NULL REFERENCES users (id),
    reason_id    smallint     NOT NULL REFERENCES hide_reasons (id),
    comment      varchar(500) NULL,
    created_at   timestamptz  NOT NULL
);

-- ---------- Журнал сервиса уведомлений (отдельная схема) ----------
CREATE SCHEMA notify;

CREATE TABLE notify.sent_emails (
    event_id   uuid         PRIMARY KEY,                -- EventId из события: одно событие — одно письмо
    user_id    uuid         NOT NULL REFERENCES users (id) ON DELETE CASCADE,
    event_type varchar(40)  NOT NULL,                   -- AccountRegistered, WorkHidden, WorkEnteredTop100
    email      varchar(254) NOT NULL,
    sent_at    timestamptz  NOT NULL
);
