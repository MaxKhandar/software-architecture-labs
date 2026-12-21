-- Демо-данные. Те же идентификаторы использует хранилище в памяти (DemoData) и scripts/smoke-test.sh.

INSERT INTO roles (id, code) VALUES (1, 'player'), (2, 'moderator');

INSERT INTO users (id, email, password_hash, display_name, is_active) VALUES
  ('11111111-1111-1111-1111-111111111111', 'maxim@example.com',  'demo-not-a-real-hash', 'Максим',  true),
  ('22222222-2222-2222-2222-222222222222', 'alexey@example.com', 'demo-not-a-real-hash', 'Алексей', true),
  ('33333333-3333-3333-3333-333333333333', 'irina@example.com',  'demo-not-a-real-hash', 'Ирина',   true);

INSERT INTO user_roles (user_id, role_id) VALUES
  ('11111111-1111-1111-1111-111111111111', 1),
  ('11111111-1111-1111-1111-111111111111', 2),   -- Максим ещё и модератор
  ('22222222-2222-2222-2222-222222222222', 1),
  ('33333333-3333-3333-3333-333333333333', 1);

INSERT INTO car_models (id, name) VALUES (1, 'Toyota AE86'), (2, 'Nissan S13');

INSERT INTO hide_reasons (id, code, title_ru, title_en) VALUES
  (1, 'offensive', 'Оскорбительное изображение', 'Offensive image'),
  (2, 'trademark', 'Чужой логотип или товарный знак', 'Third-party logo or trademark');

INSERT INTO projects (id, owner_id, car_model_id, title, mode, livery_code, image_key,
                      visibility, published_at, hidden_at, rating_sum, rating_count, entered_top100_at) VALUES
  ('aaaaaaaa-0000-0000-0000-000000000001', '11111111-1111-1111-1111-111111111111', 1,
   'AE86 «Сакура»', 'livery', 'demo-code-1', 'images/1.png', 'published', now(), NULL, 5, 1, now()),
  ('aaaaaaaa-0000-0000-0000-000000000002', '22222222-2222-2222-2222-222222222222', NULL,
   'Наклейка «Drift King»', 'element', 'demo-code-2', 'images/2.png', 'published', now(), NULL, 0, 0, NULL),
  ('aaaaaaaa-0000-0000-0000-000000000003', '11111111-1111-1111-1111-111111111111', 2,
   'Черновик S13', 'livery', 'demo-code-3', 'images/3.png', 'private', NULL, NULL, 0, 0, NULL),
  ('aaaaaaaa-0000-0000-0000-000000000004', '22222222-2222-2222-2222-222222222222', NULL,
   'Работа с чужим логотипом', 'element', 'demo-code-4', 'images/4.png', 'published', now(), now(), 0, 0, NULL);

INSERT INTO ratings (project_id, user_id, score, created_at) VALUES
  ('aaaaaaaa-0000-0000-0000-000000000001', '33333333-3333-3333-3333-333333333333', 5, now());

INSERT INTO moderation_actions (id, project_id, moderator_id, reason_id, comment, created_at) VALUES
  ('bbbbbbbb-0000-0000-0000-000000000001', 'aaaaaaaa-0000-0000-0000-000000000004',
   '11111111-1111-1111-1111-111111111111', 2, NULL, now());
