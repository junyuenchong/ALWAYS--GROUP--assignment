# Case Study Documentation

Design deliverables for the **Supermarket Survey System** entrance assessment.

---

## What you need (requirements 1–6)

| # | Requirement |
|---|-------------|
| 1 | Unlimited surveys |
| 2 | Dynamic multiple-choice questions (A/B/C…) |
| 3 | Respondent details (name, age, location, date…) |
| 4 | Outlet where survey was conducted |
| 5 | Merchandiser details (name, age, assigned outlet) |
| 6 | Login before starting a survey |

**Assumptions:** Merchandisers are pre-registered · MCQ only · Mobile runs surveys (create surveys via API) · Respondent form before questions · BCrypt passwords

---

## Task documents

| Task | What | File |
|------|------|------|
| 1 | Database tables & relationships | [01-database.md](01-database.md) + [database-init.sql](database-init.sql) |
| 2 | GUI flow & wireframes | [02-design.md](02-design.md) |
| 3 | Report designs (min. 2) | [03-reports-and-sql.md](03-reports-and-sql.md) |
| 4 | SQL for reports | [03-reports-and-sql.md](03-reports-and-sql.md) |
| 5 | Display questions from DB | [02-design.md](02-design.md) (Task 5 section) |
| — | Postman API test examples | [04-postman-api-examples.md](04-postman-api-examples.md) |

---

## Run the project

```powershell
cd backend && .\run-api.ps1          # API → http://127.0.0.1:5000/swagger
cd mobile && flutter run             # login: alice / password123
```

More detail: [backend/README.md](../backend/README.md) · [mobile/README.md](../mobile/README.md)
