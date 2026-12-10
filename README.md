# Notes — Backend

Серверная часть приложения для заметок с офлайн-first синхронизацией между устройствами.

REST API на **ASP.NET Core Minimal API**, база данных **PostgreSQL**, запуск через **Docker Compose**.

Демо-клиент: [`example/web-client`](./example/web-client)

---

## Возможности

- JWT-аутентификация: access + refresh токены
- CRUD заметок с версионированием
- Конфликт версий при обновлении: `409 Conflict`
- Дельта-выдача изменений через `?since=`
- Мягкое удаление и отдельный список удалённых заметок
- Ошибки в формате ProblemDetails
- Docker Compose для локального запуска
- Демо веб-клиент в одном HTML-файле

---

## Быстрый старт

### 1. Настроить окружение

```bash
cp .env.example .env
```

Заполнить в `.env`:

- `POSTGRES_PASSWORD`
- `JWT_SECRET` — минимум 32 байта
- `CORS_ALLOWED_ORIGINS` — если используется браузерный клиент

### 2. Запустить

```bash
docker compose up --build -d
```

### 3. Проверить

```bash
curl http://localhost:8080/health/live
```

API:

```text
http://localhost:8080
```

OpenAPI в Development:

```text
http://localhost:8080/openapi/v1.json
```

---

## Демо веб-клиент

Клиент лежит в [`example/web-client`](./example/web-client).

Запуск:

```bash
cd example/web-client
python -m http.server 5500
```

Открыть:

```text
http://localhost:5500
```

API должен быть доступен по адресу:

```text
http://localhost:8080
```

В `.env` нужно разрешить origin веб-клиента:

```env
CORS_ALLOWED_ORIGINS=http://localhost:5500,http://127.0.0.1:5500
```

Подробности: [`examples\web-client\Readme.md`](./examples/web-client/Readme.md)

---

## Основные эндпоинты

| Метод | Путь | Назначение |
|---|---|---|
| POST | `/api/auth/register` | Регистрация |
| POST | `/api/auth/login` | Логин, выдача пары токенов |
| POST | `/api/auth/refresh` | Обновление пары токенов |
| GET | `/api/notes` | Список заметок |
| GET | `/api/notes?since=...` | Дельта-выдача изменений |
| GET | `/api/notes/deleted` | Список удалённых заметок |
| POST | `/api/notes` | Создать заметку |
| GET | `/api/notes/{id}` | Получить заметку |
| PUT | `/api/notes/{id}` | Обновить заметку, требуется `version` |
| DELETE | `/api/notes/{id}` | Мягко удалить заметку |
| GET | `/health/live` | Liveness-проверка |

Полная документация API: [`docs/03-api-reference.md`](./docs/03-api-reference.md)

---

## Конфигурация

Основные переменные окружения:

| Переменная | Назначение |
|---|---|
| `POSTGRES_USER` | Пользователь PostgreSQL |
| `POSTGRES_PASSWORD` | Пароль PostgreSQL |
| `POSTGRES_DB` | Имя базы данных |
| `JWT_SECRET` | Секрет подписи JWT |
| `API_PORT` | Публикуемый порт API |
| `ASPNETCORE_ENVIRONMENT` | Среда запуска |
| `CORS_ALLOWED_ORIGINS` | Разрешённые browser origins через запятую |

Секреты не хранятся в репозитории. Для локального запуска без Docker используются user-secrets.

---

## Тесты

```bash
dotnet test
```

Интеграционные тесты Infrastructure используют PostgreSQL через Docker/Testcontainers.

---

## Структура проекта

```text
src/
  Notes.Api/             HTTP API, endpoints, contracts, middleware
  Notes.Application/     сценарии использования, интерфейсы, модели
  Notes.Infrastructure/  EF Core, PostgreSQL, JWT, хранилища
  Notes.Domain/          доменные сущности и правила

tests/                   unit и integration tests
docs/                    документация
example/web-client/      демо веб-клиент
```

---

## Документация

- [`docs/README.md`](./docs/README.md)
- [`docs/01-architecture.md`](./docs/01-architecture.md)
- [`docs/02-authentication.md`](./docs/02-authentication.md)
- [`docs/03-api-reference.md`](./docs/03-api-reference.md)
- [`docs/04-data-models.md`](./docs/04-data-models.md)
- [`docs/06-sync-strategy.md`](./docs/06-sync-strategy.md)
- [`docs/07-conventions.md`](./docs/07-conventions.md)