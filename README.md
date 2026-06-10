# Supermarket Survey System

Entrance assessment — merchandisers collect customer survey data on Android/iOS.

---

## What's in this repo

| Folder | What |
|--------|------|
| [`document/`](document/README.md) | Case study design (Tasks 1–5) |
| [`backend/`](backend/README.md) | .NET API + MySQL + Docker |
| [`mobile/`](mobile/README.md) | Flutter app |

---

## Quick start

```powershell
# 1. Backend
cd backend
.\run-api.ps1
# → http://127.0.0.1:5000/swagger

# 2. Mobile
cd mobile
flutter pub get
flutter run
```

Login: **`alice`** / **`password123`**

---

## Case study tasks

| Task | Document |
|------|----------|
| 1 Database | [document/01-database.md](document/01-database.md) |
| 2 GUI + 5 Code module | [document/02-design.md](document/02-design.md) |
| 3 Reports + 4 SQL | [document/03-reports-and-sql.md](document/03-reports-and-sql.md) |

---

## Main API endpoints

| Method | Endpoint | Purpose |
|--------|----------|---------|
| POST | `/api/auth/login` | Login |
| GET | `/api/surveys` | List surveys |
| GET | `/api/surveys/{id}/questions` | Questions + options |
| POST | `/api/survey-responses` | Submit answers |
| GET | `/api/reports/survey-summary` | Report 1 |
| GET | `/api/reports/merchandiser-performance` | Report 2 |
