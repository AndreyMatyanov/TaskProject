# TaskProject
![CI](https://github.com/AndreyMatyanov/TaskProject/actions/workflows/ci.yml/badge.svg)

Трекер задач: пользователи создают задачи, задают статус, приоритет и срок, группируют задачи по проектам.

## Стек

- ASP.NET Core (.NET 10): REST API + Razor Pages
- EF Core + PostgreSQL
- Аутентификация: JWT (API) и Cookie (веб-интерфейс)
- FluentValidation, AutoMapper, Serilog
- Docker / Docker Compose
- Тесты: xUnit, Moq, FluentAssertions, EF Core InMemory

## Структура

- `TaskProject/` — веб-приложение (контроллеры, Razor Pages, сервисы, EF Core)
- `TaskProject.Tests/` — unit-тесты сервисов

## Запуск через Docker

1. Скопируй `.env.example` в `.env` и задай значения:
   - `POSTGRES_PASSWORD` — пароль БД
   - `JWT_SECRET_KEY` — случайная строка не короче 32 символов
2. Запусти:
   ```bash
   docker compose up --build
   ```
3. API доступно на `http://localhost:8080`.

Миграции применяются автоматически при старте.

## Локальный запуск (без Docker для API)

1. Подними PostgreSQL (например, только сервис `postgres` из docker-compose).
2. Задай секреты через User Secrets:
   ```bash
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=task_database;Username=postgres;Password=..." --project TaskProject
   dotnet user-secrets set "JwtSettings:SecretKey" "<не короче 32 символов>" --project TaskProject
   ```
3. Запусти:
   ```bash
   dotnet run --project TaskProject
   ```
4. Документация API (в режиме Development): `/scalar/v1`

## Первый администратор

При регистрации всегда выдаётся роль `User`. Чтобы сделать пользователя администратором:

```bash
docker exec -it tasktracker-db psql -U postgres -d tasktracker -c "UPDATE \"Users\" SET \"Role\" = 'Admin' WHERE \"Email\" = 'you@example.com';"
```

После этого нужно войти заново: роль записывается в токен при входе.

## Тесты

```bash
dotnet test
```