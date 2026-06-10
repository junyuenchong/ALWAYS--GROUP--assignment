# Backend API

.NET 10 REST API + MySQL + Docker for the Supermarket Survey System.

**Case study docs:** [`../document/`](../document/README.md)

---

## Tech stack

| Layer | Tech |
|-------|------|
| API | ASP.NET Core, Swagger |
| Logic | MediatR CQRS (`Application/`) |
| Data | EF Core 9, MySQL 8.4 |
| Auth | BCrypt + session token |
| Tests | xUnit (10 tests) |

```
backend/
├── Api/              Controllers, DTOs, middleware
├── Application/      CQRS handlers (Auth, Survey, Report)
├── Domain/           Entities
├── Infrastructure/   DbContext, migrations, seeding
├── Tests/
├── run-api.ps1       ← start here (local dev)
└── docker-compose.yml
```

---

## Quick start

```powershell
cd backend
.\run-api.ps1
```

Opens **http://127.0.0.1:5000/swagger** — starts MySQL, frees port 5000, runs the API.

Login: **`alice`** / **`password123`**

### Manual start

```powershell
docker compose up -d mysql adminer
.\scripts\free-api-port.ps1
cd Api && dotnet run
```

> Do not run `dotnet run` and Docker API together — both use port 5000.

---

## What `run-api.ps1` does

1. Frees port 5000 (stops old API / Docker API)
2. Starts MySQL + Adminer in Docker
3. Waits for MySQL to be healthy
4. Runs `dotnet run` in `Api/`

---

## Services

| Service | URL |
|---------|-----|
| Swagger | http://127.0.0.1:5000/swagger |
| Adminer | http://localhost:8080 |
| MySQL | `localhost:3307` (user `survey_user`, pass `survey_pass`) |

**Adminer:** System = MySQL, Server = `mysql` or `localhost`, Database = `survey_system`

---

## API endpoints

| Method | Route | Purpose |
|--------|-------|---------|
| POST | `/api/auth/login` | Login |
| GET | `/api/surveys` | Active surveys |
| GET | `/api/surveys/{id}/questions` | Questions + options |
| GET | `/api/outlets` | Outlet list |
| POST | `/api/surveys` | Create survey |
| POST | `/api/survey-responses` | Submit survey |
| GET | `/api/reports/survey-summary` | Report 1 |
| GET | `/api/reports/merchandiser-performance` | Report 2 |
| GET | `/health` | Health check |

---

## CQRS (short)

| Type | Does | Example |
|------|------|---------|
| **Command** | Writes data | `LoginCommand`, `SubmitSurveyResponseCommand` |
| **Query** | Reads data | `GetSurveyQuestionsQuery`, `GetSurveySummaryQuery` |

Flow: `Controller` → `MediatR.Send()` → `Handler` → database → response DTO

---

## Docker commands

```powershell
docker compose up -d mysql adminer              # DB only (for dotnet run)
docker compose --profile docker-api up -d       # DB + API in Docker
docker compose down                             # Stop
docker compose down -v                          # Stop + wipe DB (re-seeds on restart)
docker compose ps                               # Status
docker compose logs -f mysql                    # Logs
```

---

## Migrations & seeding

Migrations run **automatically** when the API starts (`DatabaseSeeder.MigrateAndSeedAsync`).

Empty database gets: 2 outlets, 2 merchandisers, 1 sample survey (3 questions).

### Manual migration commands

```powershell
dotnet ef migrations list --project Infrastructure --startup-project Api
dotnet ef database update --project Infrastructure --startup-project Api
dotnet ef migrations add YourName --project Infrastructure --startup-project Api
```

Install tool once: `dotnet tool install --global dotnet-ef`

### Re-seed from scratch

```powershell
docker compose down -v
docker compose up -d mysql adminer
cd Api && dotnet run
```

---

## Build & test

```powershell
dotnet build Backend.sln
dotnet test Tests/Tests.csproj
```

---

## Troubleshooting

| Problem | Fix |
|---------|-----|
| Port 5000 in use | `.\scripts\free-api-port.ps1` |
| MySQL connection failed | `docker compose up -d mysql` and wait |
| Empty survey list | `docker compose down -v` then restart API |
| `dotnet ef` not found | `dotnet tool install --global dotnet-ef` |

---

## Related

- [mobile/README.md](../mobile/README.md)
- [document/README.md](../document/README.md)
