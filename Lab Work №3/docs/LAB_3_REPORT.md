# Лабораторная работа №3. Принципы проектирования на уровне методов и классов

## Титульный блок

| Поле | Значение |
|---|---|
| **Учащийся** | Хандарзянов Максим Вильданович |
| **Группа** | РИС-23-2 |
| **Вариант** | Тема ВКР — генератор кодов ливрей для игры FR Legends |
| **Ссылка на работу №1** | [LAB_1_REPORT.md](../../Lab%20Work%20№1/docs/LAB_1_REPORT.md) |
| **Ссылка на работу №2** | [LAB_2_REPORT.md](../../Lab%20Work%20№2/docs/LAB_2_REPORT.md) |
| **Хранилище** | https://github.com/MaxKhandar/software-architecture-labs |
| **Выбранный вариант использования** | UC-11 [FR-13] Оценить работу |

**Тема:** Использование принципов проектирования на уровне методов и классов.

**Цель:** Получить опыт проектирования и реализации модулей с использованием принципов KISS, YAGNI, DRY, SOLID и других.

---

## Краткое описание выбранного варианта использования

Игрок ставит оценку от 1 до 5 чужой опубликованной работе в каталоге (UC-11, FR-13). Система проверяет правила: работа есть в каталоге, она не принадлежит самому игроку, и игрок её ещё не оценивал. Затем система пересчитывает рейтинг (FR-12), и если работа впервые вошла в топ-100, публикует событие, по которому сервис уведомлений отправит письмо автору (UC-14 «extend» UC-11, FR-16). Вариант выбран, т.к. в нём много деловой логики и альтернативных ветвей, и запрос проходит все слои Backend API и оба хранилища: базу данных и брокер сообщений. Выбор основного варианта системы с генерацией ливреи (UC-01) не подходит: она выполняется на устройстве без базы данных. Компоненты: CatalogController, Security, RatingService, Domain Model, Repositories и EventPublisher контейнера Backend API, также контейнеры «База данных» и «Брокер сообщений».

---

## Оглавление

1. [Диаграмма контейнеров](#1-диаграмма-контейнеров)
2. [Диаграмма компонентов](#2-диаграмма-компонентов)
3. [Диаграмма последовательности](#3-диаграмма-последовательности)
4. [Модель базы данных](#4-модель-базы-данных)
5. [Применение основных принципов разработки](#5-применение-основных-принципов-разработки)
6. [Дополнительные принципы разработки](#6-дополнительные-принципы-разработки)
7. [Чек-лист самопроверки](#7-чек-лист-самопроверки)

---

## 1. Диаграмма контейнеров

Это диаграмма контейнеров из работы №2 без изменений состава. Для ЛР №3 на ней выделен путь варианта использования UC-11: красные толстые стрелки идут от Игрока через десктопное приложение в Backend API, оттуда в базу данных и брокер сообщений.

![Диаграмма контейнеров](./c4/02-containers.png)

**Детализируемый контейнер — `Backend API`** (залит красным): именно в нём выполняется вся деловая логика оценки, поэтому в разделах 2–5 показаны его компоненты и код. Красной рамкой обведены контейнеры, которые тоже участвуют в UC-11, но их устройство в работе не разбирается: десктопное приложение только отправляет запрос и показывает ответ, база данных PostgreSQL хранит оценки и рейтинг, а брокер RabbitMQ принимает событие о топ-100. Сервис уведомлений и хранилище файлов в сценарии не участвуют: письмо автору сервис уведомлений отправит позже, когда сам заберёт событие из брокера, то есть уже после того, как игрок получил ответ (асинхронно).

Исходник: [`docs/c4/02-containers.puml`](./c4/02-containers.puml).

---

## 2. Диаграмма компонентов

Это диаграмма компонентов контейнера Backend API из работы №2. Красной заливкой выделены компоненты, код которых приведён в работе, красной рамкой — компоненты, которые участвуют в сценарии без детализации кода.

![Диаграмма компонентов](./c4/03-components-api.png)

| № | Компонент | Роль | Функциональное требование | Файл с кодом |
|---|---|---|---|---|
| [1] | `CatalogController` | Контроллер (программный интерфейс) | FR-13 | [`src/LiveryGenerator.Api/Controllers/CatalogController.cs`](../src/LiveryGenerator.Api/Controllers/CatalogController.cs), [`Contracts/RateWorkContracts.cs`](../src/LiveryGenerator.Api/Contracts/RateWorkContracts.cs), [`ErrorHandling/DomainExceptionFilter.cs`](../src/LiveryGenerator.Api/ErrorHandling/DomainExceptionFilter.cs) |
| [2] | `Security` | Инфраструктура (проверка JWT) | FR-08, NFR-05 | [`src/LiveryGenerator.Api/Auth/AuthenticationSetup.cs`](../src/LiveryGenerator.Api/Auth/AuthenticationSetup.cs) |
| [3] | `RatingService` | Служба (сценарий) | FR-12, FR-13, FR-16 | [`src/LiveryGenerator.Application/Ratings/RatingService.cs`](../src/LiveryGenerator.Application/Ratings/RatingService.cs) |
| [4] | `Domain Model` | Предметная область | FR-10, FR-12, FR-13 | [`src/LiveryGenerator.Domain/Projects/Project.cs`](../src/LiveryGenerator.Domain/Projects/Project.cs), [`Ratings/Score.cs`](../src/LiveryGenerator.Domain/Ratings/Score.cs), [`Ratings/Rating.cs`](../src/LiveryGenerator.Domain/Ratings/Rating.cs), [`Catalog/CatalogRanking.cs`](../src/LiveryGenerator.Domain/Catalog/CatalogRanking.cs) |
| [5] | `Repositories` | Хранилище | — | [`src/LiveryGenerator.Infrastructure/Persistence/EfRepositories.cs`](../src/LiveryGenerator.Infrastructure/Persistence/EfRepositories.cs), [`AppDbContext.cs`](../src/LiveryGenerator.Infrastructure/Persistence/AppDbContext.cs), интерфейсы в [`Application/Abstractions`](../src/LiveryGenerator.Application/Abstractions) |
| [6] | `EventPublisher` | Публикация событий | FR-16 | [`src/LiveryGenerator.Infrastructure/Messaging/RabbitMqEventPublisher.cs`](../src/LiveryGenerator.Infrastructure/Messaging/RabbitMqEventPublisher.cs), событие [`WorkEnteredTop100.cs`](../src/LiveryGenerator.Application/Events/WorkEnteredTop100.cs) |
| — | База данных | Контейнер PostgreSQL 16 | — | [`db/schema.sql`](../db/schema.sql), [`db/seed.sql`](../db/seed.sql) |
| — | Брокер сообщений | Контейнер RabbitMQ 3.13 | FR-16 | [`docker-compose.yml`](../docker-compose.yml) |

Исходник: [`docs/c4/03-components-api.puml`](./c4/03-components-api.puml).

Компонент Domain Model на диаграмме C4 — один прямоугольник, а в коде это отдельный проект `LiveryGenerator.Domain`. Repositories — это интерфейсы в `Application/Abstractions` и их реализации в `Infrastructure`. Так компоненты C4 разложены по слоям решения:

```
src/
├── LiveryGenerator.Domain          Domain Model: Project, Rating, Score, правила, ошибки
├── LiveryGenerator.Application     RatingService + интерфейсы хранилищ и публикатора
├── LiveryGenerator.Infrastructure  Repositories (EF Core + PostgreSQL), EventPublisher (RabbitMQ),
│                                   реализации в памяти для запуска без Docker
└── LiveryGenerator.Api             CatalogController, Security, обработка ошибок, Program.cs
```

---

## 3. Диаграмма последовательности

Диаграмма показывает UC-11 «Оценить работу» целиком: от нажатия кнопки в десктопном приложении до записи в PostgreSQL, публикации события в RabbitMQ и ответа игроку. Участники — компоненты из диаграмм компонентов ЛР №2, имена методов и параметров совпадают с кодом.

![Диаграмма последовательности](./sequence/uc11-rate-work.png)

Исходник: [`docs/sequence/uc11-rate-work.puml`](./sequence/uc11-rate-work.puml) (PlantUML).

**Пояснения к сценарию:**

1. Десктопное приложение отправляет `POST /api/catalog/works/{workId}/ratings` с JWT. Security определяет игрока, CatalogController собирает команду и передаёт её в `RatingService.RateAsync`.
2. Служба проверяет диапазон оценки (`Score.From`), загружает проект через `IProjectRepository` и узнаёт через `IRatingRepository`, оценивал ли игрок эту работу. Оба обращения — запросы `SELECT` к базе данных.
3. **Точка ветвления (`alt`)** — метод предметной области `Project.Rate`. Если работы нет в каталоге, она своя или уже оценена, бросается исключение. `DomainExceptionFilter` превращает его в ответ 404, 403 или 409 с кодом ошибки, и приложение показывает игроку сообщение.
4. Если оценка принята, служба узнаёт место работы в каталоге (`ICatalogRanking`), отмечает первое попадание в топ-100 и одной транзакцией сохраняет оценку и новый рейтинг. **Необязательная ветвь (`opt`)**: если работа впервые вошла в топ-100, `EventPublisher` публикует `WorkEnteredTop100` в RabbitMQ, а письмо автору отправит сервис уведомлений.
5. Клиенту возвращается `200 OK` с новой средней оценкой, числом оценок и местом в каталоге.

---

## 4. Модель базы данных

![Базы данных](./db-classes.png)

```mermaid
erDiagram
    roles {
        smallint id PK "NOT NULL"
        varchar(32) code UK "NOT NULL: player, moderator"
    }
    users {
        uuid id PK "NOT NULL"
        varchar(254) email UK "NOT NULL"
        varchar(255) password_hash "NOT NULL, Argon2id"
        varchar(50) display_name "NOT NULL"
        char(2) ui_language "NOT NULL, ru | en"
        boolean is_active "NOT NULL"
        timestamptz created_at "NOT NULL"
    }
    user_roles {
        uuid user_id PK,FK "NOT NULL"
        smallint role_id PK,FK "NOT NULL"
    }
    activation_codes {
        uuid user_id PK,FK "NOT NULL"
        varchar(255) code_hash "NOT NULL"
        timestamptz expires_at "NOT NULL, +24 ч"
        smallint attempts "NOT NULL"
    }
    car_models {
        smallint id PK "NOT NULL"
        varchar(64) name UK "NOT NULL"
    }
    projects {
        uuid id PK "NOT NULL"
        uuid owner_id FK "NOT NULL"
        smallint car_model_id FK "NULL: пусто для элемента"
        varchar(80) title "NOT NULL"
        varchar(16) mode "NOT NULL, livery | element"
        text livery_code "NOT NULL"
        varchar(200) image_key "NOT NULL, ключ в MinIO"
        varchar(200) preview_key "NULL"
        varchar(16) visibility "NOT NULL, private | published"
        timestamptz published_at "NULL"
        timestamptz hidden_at "NULL"
        integer rating_sum "NOT NULL"
        integer rating_count "NOT NULL"
        timestamptz entered_top100_at "NULL"
        timestamptz created_at "NOT NULL"
    }
    ratings {
        uuid project_id PK,FK "NOT NULL"
        uuid user_id PK,FK "NOT NULL"
        integer score "NOT NULL, 1..5"
        timestamptz created_at "NOT NULL"
    }
    hide_reasons {
        smallint id PK "NOT NULL"
        varchar(32) code UK "NOT NULL"
        varchar(100) title_ru "NOT NULL"
        varchar(100) title_en "NOT NULL"
    }
    moderation_actions {
        uuid id PK "NOT NULL"
        uuid project_id FK "NOT NULL"
        uuid moderator_id FK "NOT NULL"
        smallint reason_id FK "NOT NULL"
        varchar(500) comment "NULL"
        timestamptz created_at "NOT NULL"
    }
    sent_emails {
        uuid event_id PK "NOT NULL, схема notify"
        uuid user_id FK "NOT NULL"
        varchar(40) event_type "NOT NULL"
        varchar(254) email "NOT NULL"
        timestamptz sent_at "NOT NULL"
    }

    users ||--|{ user_roles : "имеет роли"
    roles ||--o{ user_roles : "назначена"
    users ||--o| activation_codes : "ждёт активации"
    users ||--o{ projects : "владеет"
    car_models |o--o{ projects : "модель авто"
    users ||--o{ ratings : "ставит"
    projects ||--o{ ratings : "получает"
    projects ||--o{ moderation_actions : "скрыта"
    users ||--o{ moderation_actions : "модерирует"
    hide_reasons ||--o{ moderation_actions : "причина"
    users ||--o{ sent_emails : "получает письма"
```

Исходники: [`docs/db/erd.mmd`](./db/erd.mmd) (Mermaid) и [`db/schema.sql`](../db/schema.sql) — та же модель в виде DDL для PostgreSQL. Схема проверена: `schema.sql` и `seed.sql` выполнены на PostgreSQL 16 без ошибок.

**Обозначения:** PK — первичный ключ, FK — внешний ключ, UK — уникальное поле, `NOT NULL` — поле обязательно, `NULL` — может быть пустым. Кратности показаны в нотации Crow's Foot: `||` — ровно один, `o|` — ноль или один, `|{` — один или много, `o{` — ноль или много.

**Пояснения:**

В модели 10 сущностей. Центральные — `users` (аккаунты, FR-07) и `projects` (облачные проекты, они же работы каталога, FR-09 – FR-12). Связи «многие ко многим» (\*..\*) реализованы таблицами-связками с составным первичным ключом. `user_roles` связывает пользователей и роли, причём у каждого пользователя **одна или несколько** ролей (1..\*): модератор — это игрок с дополнительной ролью, как обобщение акторов в ЛР №1. `ratings` связывает пользователей и работы, и ключ `(project_id, user_id)` на уровне базы не даёт поставить вторую оценку (FR-13). Кратность **0..1** у `activation_codes`: у пользователя не больше одного действующего кода, повторная отправка заменяет его (FR-07). У `car_models` тоже 0..1: в режиме «элемент» проект не привязан к модели автомобиля, поэтому внешний ключ может быть пустым (FR-02).

Почему именно так:
- `rating_sum` и `rating_count` хранятся прямо в `projects`. Каталог по умолчанию сортируется по рейтингу (FR-12), и без этих полей каждая страница пересчитывала бы средние по всей таблице `ratings`.
- `hide_reasons` — справочник с текстами на русском и английском, потому что модератор выбирает причину из списка (FR-15), а письмо автору уходит на его языке.
- `sent_emails` лежит в отдельной схеме `notify`, ей владеет сервис уведомлений (ЛР №2). Первичный ключ `event_id` защищает от повторной отправки письма на одно событие.
- `livery_code` — код ливреи: хранит как есть, его семантика известна только на уровне десктопа (NFR-04).
- Изображения хранятся в MinIO, в базе — только ключи объектов.

---

## 5. Применение основных принципов разработки

### Как запустить код

Код — сквозной срез UC-11 через все слои Backend API на C# / ASP.NET Core 8. Запустить его можно двумя способами:

| Режим | Что нужно | Команды |
|---|---|---|
| **InMemory** — без Docker, данные в памяти | .NET 8 SDK | `cd src` → `dotnet run --project LiveryGenerator.Api --launch-profile InMemory` |
| **Postgres** — PostgreSQL + RabbitMQ | .NET 8 SDK, Docker | `docker compose up -d` → `cd src` → `dotnet run --project LiveryGenerator.Api --launch-profile Postgres` |

После запуска команда `bash scripts/smoke-test.sh` проходит по всем ветвям сценария. То же можно сделать запросами из [`requests.http`](../src/LiveryGenerator.Api/requests.http). Пользователь в режиме разработки передаётся заголовком `X-Dev-User-Id`. В рабочем режиме его заменяет JWT, который выдаёт AuthController (FR-08); этот контроллер относится к другому сценарию и в срез не входит.

Снимок запуска в режиме InMemory: все 8 ветвей дают ожидаемые коды ответа, а при первом попадании работы в топ-100 в журнале появляется событие `WorkEnteredTop100`.

![Запуск](./run/smoke-test.png)

### Сводная таблица

| Принцип | Где применён | Фрагмент / файл | Что даёт |
|---|---|---|---|
| **KISS** | Рейтинг работы — два счётчика в `Project` | [`Project.cs`](../src/LiveryGenerator.Domain/Projects/Project.cs) — `Rate`, `AverageRating` | Рейтинг обновляется двумя сложениями, каталог сортируется без пересчёта средних |
| **YAGNI** | Чего нет в срезе: изменения оценки, обобщённого репозитория, сложной формулы рейтинга | [`User.cs`](../src/LiveryGenerator.Domain/Users/User.cs) — три поля вместо всей таблицы | Код только под FR-12, FR-13, FR-16, без заделов «на будущее» |
| **DRY** | Правило порядка каталога в одном месте | [`CatalogRanking.cs`](../src/LiveryGenerator.Domain/Catalog/CatalogRanking.cs) | SQL и хранилище в памяти не могут разойтись в том, кто выше в рейтинге |
| **SRP** | Контроллер, служба, сущность, хранилище, публикатор | [`RatingService.cs`](../src/LiveryGenerator.Application/Ratings/RatingService.cs) | У каждого класса одна причина для изменения |
| **OCP** | Публикатор событий: ключ маршрутизации — имя типа | [`RabbitMqEventPublisher.cs`](../src/LiveryGenerator.Infrastructure/Messaging/RabbitMqEventPublisher.cs) | Новое событие (`WorkHidden`) добавляется без правок публикатора |
| **LSP** | Две реализации `IEventPublisher` | [`IEventPublisher.cs`](../src/LiveryGenerator.Application/Abstractions/IEventPublisher.cs), [`InMemoryEventPublisher.cs`](../src/LiveryGenerator.Infrastructure/InMemory/InMemoryEventPublisher.cs) | `RatingService` работает с RabbitMQ и с памятью без единой проверки типа |
| **ISP** | Узкие интерфейсы хранилищ для `RatingService` | [`Application/Abstractions`](../src/LiveryGenerator.Application/Abstractions) | Служба видит только 6 методов, которые вызывает, а не весь доступ к каталогу |
| **DIP** | `RatingService` зависит от интерфейсов, реализации связываются в одном месте | [`DependencyInjection.cs`](../src/LiveryGenerator.Infrastructure/DependencyInjection.cs), `.csproj` | PostgreSQL и RabbitMQ заменяемы, сценарий от них не зависит |

### 5.1 KISS — «делай проще»

**Где:** [`src/LiveryGenerator.Domain/Projects/Project.cs`](../src/LiveryGenerator.Domain/Projects/Project.cs).

```csharp
// Рейтинг хранится двумя числами прямо в проекте
public int RatingSum { get; private set; }     // сумма всех оценок
public int RatingCount { get; private set; }   // сколько оценок поставлено

// Средняя оценка — одно деление, без перебора всех оценок
public double AverageRating => RatingCount == 0 ? 0 : (double)RatingSum / RatingCount;

public Rating Rate(Guid raterId, Score score, bool alreadyRatedByRater, DateTimeOffset now)
{
    // Сначала проверки правил FR-13, по одной строке на правило
    if (!IsInCatalog)                      // работа не опубликована или скрыта модератором
        throw new WorkNotFoundException(Id);
    if (raterId == OwnerId)                // свою работу оценивать нельзя
        throw new CannotRateOwnWorkException();
    if (alreadyRatedByRater)               // вторую оценку ставить нельзя
        throw new AlreadyRatedException();

    // Потом изменение: новая оценка учитывается двумя сложениями
    RatingSum += score.Value;
    RatingCount++;
    return new Rating(Id, raterId, score, now);
}
```

**Что даёт:** KISS требует из работающих решений выбирать самое простое, поэтому рейтинг хранится как сумма и количество оценок: новая оценка учитывается двумя сложениями, а средняя считается одним делением, без перебора всех оценок, кэшей и фоновых задач. Метод `Rate` читается сверху вниз как текст FR-13 (сначала три проверки, потом изменение), поэтому при любой ошибке проект остаётся прежним, а логику легко проверить глазами.

### 5.2 YAGNI — «не понадобится — не делай»

**Где:** весь срез. Пример — [`src/LiveryGenerator.Domain/Users/User.cs`](../src/LiveryGenerator.Domain/Users/User.cs).

```csharp
/// Пользователь в объёме, нужном сценарию оценки: кому отправить письмо о топ-100.
/// Пароль, роли и активация относятся к другим сценариям (UC-06, UC-07) и здесь не нужны.
public sealed class User
{
    public Guid Id { get; private set; }
    public string Email { get; private set; } = "";
    public string DisplayName { get; private set; } = "";
}
```

Что сознательно **не** сделано:

| Не реализовано | Почему |
|---|---|
| Изменение и удаление своей оценки | В FR-13 этого нет. Если появится, это будет новый метод `Project.ChangeRating`, а не переделка |
| Обобщённый репозиторий `IRepository<T>` с CRUD | Универсальный шаблон дал бы каждой таблице одинаковый набор действий «создать, прочитать, изменить, удалить», большая часть которого сценарию не нужна, + два нужных действия («оценивал ли уже игрок» и «место в рейтинге») всё равно пришлось бы писать отдельно |
| Байесовская средняя, «минимум N оценок для топа» | FR-12 требует просто сортировать по рейтингу. Формулу можно усложнить, когда в каталоге появятся реальные данные |

**Что даёт:** YAGNI запрещает писать код «на всякий случай» под функции, которых нет в требованиях: такой код может никогда не пригодиться, а поддерживать и проверять его придётся уже сейчас. Поэтому в срезе реализовано только то, что требуют FR-12, FR-13 и FR-16. Например, класс `User` содержит три поля из семи столбцов таблицы `users`, потому что сценарию оценки нужен только email автора. Каждый пункт таблицы выше — осознанное решение «не сейчас» с условием, при котором его стоит пересмотреть, а не забытая функция.

### 5.3 DRY — «не повторяйся»

**Где:** [`src/LiveryGenerator.Domain/Catalog/CatalogRanking.cs`](../src/LiveryGenerator.Domain/Catalog/CatalogRanking.cs) и два места, где правило используется.

```csharp
// Правило порядка каталога (FR-12) — одно на всю систему
public static Expression<Func<Project, bool>> RankedAbove(Project work)
{
    var id = work.Id;
    long sum = work.RatingSum;
    long count = work.RatingCount;

    return p => p.Id != id
                && p.Visibility == ProjectVisibility.Published
                && p.HiddenAt == null
                && p.RatingCount > 0
                && ((long)p.RatingSum * count > sum * p.RatingCount
                    || ((long)p.RatingSum * count == sum * p.RatingCount && p.RatingCount > count));
}
```

```csharp
// PostgreSQL: EF Core переводит выражение в SELECT COUNT(*) ... WHERE ...
db.Projects.CountAsync(CatalogRanking.RankedAbove(work), ct);

// Память: то же выражение компилируется в обычную функцию
store.Projects.Count(CatalogRanking.RankedAbove(work).Compile());
```

**Что даёт:** DRY требует, чтобы каждое правило было записано в коде один раз: если скопировать его в два места, однажды исправят одно и забудут второе, и программа начнёт вести себя по-разному. Здесь правило «кто выше в рейтинге» записано только в `CatalogRanking.RankedAbove`, и его используют оба хранилища: для PostgreSQL библиотека EF Core переводит его в SQL-запрос, а хранилище в памяти выполняет как обычную функцию, поэтому они не могут разойтись. Если правило поменяется, например появится минимальное число оценок для попадания в топ, исправить нужно одно место. Так же устроены ещё два правила: диапазон оценки 1–5 проверяется только в `Score.From`, а превращение ошибок в HTTP-ответы — только в `DomainExceptionFilter`, без повторения в каждом действии контроллера.

### 5.4 SRP — принцип единственной ответственности

**Где:** [`CatalogController.cs`](../src/LiveryGenerator.Api/Controllers/CatalogController.cs), [`RatingService.cs`](../src/LiveryGenerator.Application/Ratings/RatingService.cs), [`Project.cs`](../src/LiveryGenerator.Domain/Projects/Project.cs), [`EfRepositories.cs`](../src/LiveryGenerator.Infrastructure/Persistence/EfRepositories.cs), [`RabbitMqEventPublisher.cs`](../src/LiveryGenerator.Infrastructure/Messaging/RabbitMqEventPublisher.cs).

```csharp
public async Task<RateWorkResult> RateAsync(RateWorkCommand command, CancellationToken ct)
{
    var score = Score.From(command.Score);

    var work = await projects.GetByIdAsync(command.WorkId, ct)
               ?? throw new WorkNotFoundException(command.WorkId);
    var alreadyRated = await ratings.ExistsAsync(work.Id, command.RaterId, ct);
    var now = clock.GetUtcNow();

    var rating = work.Rate(command.RaterId, score, alreadyRated, now);   // правила — в предметной области
    ratings.Add(rating);

    var worksAbove = await ranking.CountRankedAboveAsync(work, ct);
    var enteredTop100 = work.TryMarkEnteredTop100(worksAbove, now);

    await unitOfWork.SaveChangesAsync(ct);                              // хранение — в репозиториях

    if (enteredTop100)
    {
        var authorEmail = await users.GetEmailAsync(work.OwnerId, ct);
        await events.PublishAsync(new WorkEnteredTop100(/* ... */), ct); // доставка — в публикаторе
    }

    return new RateWorkResult(work.Id, work.AverageRating, work.RatingCount, Place: worksAbove + 1);
}
```

| Класс | Отвечает за | Изменится, если… |
|---|---|---|
| `CatalogController` | HTTP: маршрут, JSON, пользователь из токена | поменяется программный интерфейс |
| `RatingService` | порядок шагов сценария UC-11 | поменяется сценарий |
| `Project` | деловые правила оценки и топ-100 | поменяются правила FR-13 |
| `EfRatingRepository` и др. | SQL и сопоставление с таблицами | поменяется схема базы данных |
| `RabbitMqEventPublisher` | отправка события в брокер сообщений RabbitMQ | вместо RabbitMQ возьмём другой брокер |
| `DomainExceptionFilter` | превращение ошибок в ответы 4xx | поменяется формат ошибок API |

**Что даёт:** у каждого класса одна причина для изменения. Служба не знает ни SQL, ни HTTP, ни AMQP, а правила FR-13 можно проверить на одном объекте `Project` без базы и сервера.

### 5.5 OCP — принцип открытости/закрытости

**Где:** [`src/LiveryGenerator.Infrastructure/Messaging/RabbitMqEventPublisher.cs`](../src/LiveryGenerator.Infrastructure/Messaging/RabbitMqEventPublisher.cs).

```csharp
public Task PublishAsync(IIntegrationEvent @event, CancellationToken ct)
{
    var eventType = @event.GetType();
    var routingKey = eventType.Name;                         // "WorkEnteredTop100", "WorkHidden", ...
    var body = JsonSerializer.SerializeToUtf8Bytes(@event, eventType);

    lock (_sync)
    {
        var properties = _channel.CreateBasicProperties();
        properties.Persistent = true;
        properties.MessageId = @event.EventId.ToString();
        properties.Type = routingKey;
        _channel.BasicPublish(_exchange, routingKey, properties, body);
        _channel.WaitForConfirmsOrDie(TimeSpan.FromSeconds(5));
    }
    return Task.CompletedTask;
}
```

```csharp
// Чтобы добавить событие о скрытии работы (FR-15 → FR-16), достаточно нового класса:
public sealed record WorkHidden(Guid EventId, DateTimeOffset OccurredAt,
    Guid WorkId, Guid AuthorId, string AuthorEmail, string ReasonCode) : IIntegrationEvent;
```

**Что даёт:** OCP требует, чтобы класс был закрыт для изменения, но открыт для расширения: новое поведение добавляется новым кодом, а старый, уже проверенный, не трогается, так же как новый прибор подключают к розетке, не переделывая проводку. `RabbitMqEventPublisher` не проверяет, какое событие ему передали, а берёт ключ маршрутизации из имени класса события. Поэтому для каждого нового события (в ЛР №2 их три: `AccountRegistered`, `WorkHidden`, `WorkEnteredTop100`) достаточно описать новый класс, как `WorkHidden` во втором фрагменте, а сам публикатор не меняется. Нарушением OCP был бы `switch` по типам событий внутри публикатора: тогда каждое новое событие требовало бы правки и перепроверки уже работающего кода. Так же устроен `DomainExceptionFilter`: HTTP-статус выбирается по виду ошибки (`ErrorKind`), поэтому новая ошибка предметной области не требует правки фильтра.

### 5.6 LSP — принцип подстановки Барбары Лисков

**Где:** [`IEventPublisher.cs`](../src/LiveryGenerator.Application/Abstractions/IEventPublisher.cs) и две реализации: [`RabbitMqEventPublisher.cs`](../src/LiveryGenerator.Infrastructure/Messaging/RabbitMqEventPublisher.cs), [`InMemoryEventPublisher.cs`](../src/LiveryGenerator.Infrastructure/InMemory/InMemoryEventPublisher.cs).

```csharp
/// Контракт для всех реализаций: метод завершается, когда событие принято к доставке;
/// если принять его не удалось, бросается исключение. Других побочных эффектов нет.
public interface IEventPublisher
{
    Task PublishAsync(IIntegrationEvent @event, CancellationToken ct);
}
```

```csharp
// Для запуска без RabbitMQ: тот же контракт, событие сохраняется в памяти и пишется в журнал
public sealed class InMemoryEventPublisher(ILogger<InMemoryEventPublisher> logger) : IEventPublisher
{
    public ConcurrentQueue<IIntegrationEvent> Published { get; } = new();

    public Task PublishAsync(IIntegrationEvent @event, CancellationToken ct)
    {
        Published.Enqueue(@event);
        logger.LogInformation("Событие {EventType} опубликовано: {Payload}", /* ... */);
        return Task.CompletedTask;
    }
}
```

**Что даёт:** LSP требует, чтобы любую реализацию интерфейса можно было подставить вместо другой без сюрпризов: она должна выполнять всё, что обещает интерфейс, и не требовать от вызывающего кода дополнительных проверок. Интерфейс `IEventPublisher` обещает «приму любое событие к доставке, а если не смогу — сообщу исключением», и обе реализации это обещание выполняют: `RabbitMqEventPublisher` отправляет событие в брокер, а `InMemoryEventPublisher` сохраняет его в памяти и пишет в журнал. Поэтому `RatingService` работает с любой из них одинаково, без проверок вида `if (events is RabbitMqEventPublisher)`: весь сценарий проверен в режиме InMemory (снимок запуска выше), а с RabbitMQ работает без изменений. Нарушил бы LSP, например, публикатор, который для `WorkEnteredTop100` бросает `NotSupportedException`: формально он реализует интерфейс, но вызывающий код пришлось бы защищать проверками конкретного типа.

### 5.7 ISP — принцип разделения интерфейсов

**Где:** [`src/LiveryGenerator.Application/Abstractions/`](../src/LiveryGenerator.Application/Abstractions).

```csharp
public interface IProjectRepository { Task<Project?> GetByIdAsync(Guid projectId, CancellationToken ct); }

public interface IRatingRepository
{
    Task<bool> ExistsAsync(Guid projectId, Guid userId, CancellationToken ct);
    void Add(Rating rating);
}

public interface ICatalogRanking { Task<int> CountRankedAboveAsync(Project work, CancellationToken ct); }

public interface IUserRepository { Task<string> GetEmailAsync(Guid userId, CancellationToken ct); }

public interface IUnitOfWork { Task SaveChangesAsync(CancellationToken ct); }
```

**Что даёт:** вместо одного «толстого» `ICatalogRepository` с выдачей страниц, фильтрами, скрытием, кодом работы и оценками `RatingService` зависит от пяти маленьких интерфейсов и видит ровно те методы, которые вызывает. Будущий `CatalogService` (FR-11, FR-14) получит свой интерфейс чтения страниц и не будет зависеть от методов оценки. Изменение одного интерфейса не заставляет перекомпилировать и перепроверять чужие сценарии. Сохранение (`IUnitOfWork`) вынесено отдельно: репозитории только читают и добавляют, а транзакцией управляет служба.

### 5.8 DIP — принцип инверсии зависимостей

**Где:** [`RatingService.cs`](../src/LiveryGenerator.Application/Ratings/RatingService.cs), [`DependencyInjection.cs`](../src/LiveryGenerator.Infrastructure/DependencyInjection.cs), ссылки между проектами в `.csproj`.

```csharp
// Модуль верхнего уровня зависит только от абстракций, объявленных в Application
public sealed class RatingService(
    IProjectRepository projects,
    IRatingRepository ratings,
    IUserRepository users,
    ICatalogRanking ranking,
    IUnitOfWork unitOfWork,
    IEventPublisher events,
    TimeProvider clock)
```

```csharp
// Модули нижнего уровня реализуют эти абстракции; связываются они в одном месте
services.AddScoped<IProjectRepository, EfProjectRepository>();
services.AddScoped<IRatingRepository, EfRatingRepository>();
services.AddScoped<ICatalogRanking, EfCatalogRanking>();
services.AddSingleton<IEventPublisher, RabbitMqEventPublisher>();
```

```
Направление ссылок между проектами:

LiveryGenerator.Api ──► LiveryGenerator.Infrastructure ──► LiveryGenerator.Application ──► LiveryGenerator.Domain
        └─────────────────────────────────────────────────────────►┘
Application не ссылается на Infrastructure, EF Core и RabbitMQ.Client.
```

**Что даёт:** DIP требует, чтобы деловая логика не зависела от технических деталей (какая база данных, какой брокер): обе стороны зависят от интерфейса, а интерфейс принадлежит логике. В конструкторе `RatingService` нет ни PostgreSQL, ни RabbitMQ, только интерфейсы из проекта `Application`, а их реализации лежат в `Infrastructure` и подставляются в одном месте, в `DependencyInjection.cs`; проект `Application` при этом вообще не ссылается на `Infrastructure`. Благодаря этому сценарий UC-11 работает и с PostgreSQL и RabbitMQ, и с хранилищем в памяти (режим InMemory), без единой правки в службе и предметной области. Время тоже передаётся через абстракцию (`TimeProvider`), поэтому правило «впервые в топ-100» можно проверить с любой заданной датой.

---

## 6. Дополнительные принципы разработки

### 6.1 BDUF — масштабное проектирование прежде всего

**Что это:** вся система детально проектируется до начала разработки — все модули, классы, схема данных и интерфейсы, а код пишется по готовому проекту.

**Применимость в проекте:** главная часть ВКР — собственный алгоритм размещения декалей (DecalPlacer). Его параметры, промежуточные структуры данных и даже разбиение на шаги зависят от результатов экспериментов: сколько декалей уходит на реальные изображения и укладывается ли размещение в 10 минут (NFR-01, NFR-02). Заранее спроектировать это в деталях нельзя. Серверная часть необязательна, и её объём может сократиться. При этом часть решений действительно нужно принять до кода, потому что их дорого менять позже: формат кода ливреи разобран заранее, ядро LiveryCore отделено от UI (NFR-03), а архитектура контейнеров и схема базы данных зафиксированы в ЛР №2–3.

**Заключение:** **отклоняем** BDUF в чистом виде. Заранее проектируем только «несущие» решения: границы контейнеров, изоляцию формата в LiveryCodeAdapter, схему данных. Классы и алгоритм генерации проектируем по ходу разработки, по результатам экспериментов.

### 6.2 SoC — разделение ответственности

**Что это:** система делится на части, каждая из которых решает одну задачу и как можно меньше знает о других.

**Применимость в проекте:** разделение заложено на всех уровнях. На уровне контейнеров генерация выполняется только на клиенте, Backend API отвечает за аккаунты и каталог, а отправку писем вынесли в отдельный сервис уведомлений за RabbitMQ (ЛР №2). На уровне компонентов ядро LiveryCore не знает об Avalonia (NFR-03), а формат кода игры заключён в одном адаптере (NFR-04). На уровне кода в этой работе: HTTP — в контроллере, сценарий — в службе, правила — в предметной области, SQL — в репозиториях, AMQP — в публикаторе (раздел 5.4).

**Заключение:** **применяем.** Для проекта это не формальность. Смена формата кода игрой (SH-05) должна затрагивать один модуль, а перенос ядра в мобильный клиент (FR-18) возможен только при ядре без зависимостей от интерфейса.

### 6.3 MVP — минимально жизнеспособный продукт

**Что это:** первая версия с минимальным набором функций, который уже решает главную задачу пользователя и позволяет получить обратную связь.

**Применимость в проекте:** границы MVP прямо задаёт приоритизация MoSCoW из ЛР №1. Must-требования FR-01 – FR-06 — генерация кода по изображению, подгонка под лимит декалей, копирование и локальный файл проекта — уже решают главную задачу игрока: получить ливрею, не расставляя декали вручную. Им не нужны ни сервер, ни аккаунт. Облако, каталог, оценки и уведомления (Should) добавляют ценность, но игрок пользуется генератором и без них. Его можно выложить игрокам FR Legends и по их отзывам понять, какие функции сервера действительно нужны.

**Заключение:** **применяем.** MVP — десктопный генератор без сервера (FR-01 – FR-06), его же защищаем как ВКР. Сценарий UC-11 из этой работы относится к следующему инкременту и сделан в рамках курса.

### 6.4 PoC — доказательство концепции

**Что это:** небольшой опытный образец, который проверяет, что рискованная идея вообще осуществима, прежде чем строить на ней продукт.

**Применимость в проекте:** главный риск проекта — не сервер, а алгоритм. Неизвестно, даст ли векторизация с отрисовкой границ фигур декалями заметно меньше слоёв, чем попиксельная отрисовка и Geometrize (NFR-02), и уложится ли размещение в 10 минут (NFR-01). PoC для этого — консольная программа без интерфейса: несколько тестовых изображений → Vectorizer → DecalPlacer → код ливреи → импорт в игру (FR-03) и сравнение числа декалей с аналогами. Серверной части PoC не нужен: ASP.NET Core, PostgreSQL и RabbitMQ — проверенные технологии.

**Заключение:** **применяем** для ядра генерации, до разработки интерфейса на Avalonia. Если PoC покажет, что выигрыша по слоям нет или время больше 10 минут, алгоритм меняется на раннем этапе, пока на нём не построен остальной продукт.

---

## 7. Чек-лист самопроверки

- [x] Диаграммы модели C4 из работы №2 присутствуют, детализируемый контейнер (Backend API) и компоненты выделены
- [x] Диаграмма последовательности: действительные контейнеры и компоненты модели C4, методы с параметрами, ветви `alt` и `opt`, у каждого вызова есть ответ
- [x] Модель базы данных: 10 сущностей, атрибуты с типами и обязательностью, PK / FK / UK, связи 1..\*, 0..1, \*..\* в нотации Crow's Foot
- [x] Код: сквозной срез UC-11 через все слои: контроллер → служба → предметная область → хранилище → база данных, плюс публикация события
- [x] Таблица «принцип → где → фрагмент → что даёт» заполнена для восьми принципов
- [x] По каждому дополнительному принципу — заключение с привязкой к проекту
- [x] Исходные тексты диаграмм зафиксированы в репозитории (`docs/c4/*.puml`, `docs/sequence/*.puml`, `docs/db/erd.mmd`, `db/schema.sql`)
- [x] Код собирается и запускается, приложен снимок экрана с запуском (`docs/run/smoke-test.png`)
