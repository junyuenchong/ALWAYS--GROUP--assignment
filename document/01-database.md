# Task 1: Database Structure

**DDL file:** [`database-init.sql`](database-init.sql)  
**Live schema:** EF migrations in `backend/Infrastructure/Migrations/`

---

## Assumptions

| # | Assumption |
|---|------------|
| 1 | Merchandisers pre-registered; must log in |
| 2 | One home outlet per merchandiser; any outlet per survey session |
| 3 | Multiple-choice questions only (A, B, C…) |
| 4 | Same person can complete a survey on different days |
| 5 | `survey_responses` = one session; `response_answers` = one pick per question |
| 6 | Passwords stored as BCrypt hashes |
| 7 | No limit on number of surveys |

---

## ER diagram

```mermaid
erDiagram
    outlets ||--o{ merchandisers : assigned
    outlets ||--o{ survey_responses : at
    merchandisers ||--o{ surveys : creates
    merchandisers ||--o{ survey_responses : conducts
    surveys ||--o{ questions : contains
    questions ||--o{ answer_options : has
    respondents ||--o{ survey_responses : participates
    surveys ||--o{ survey_responses : instance
    survey_responses ||--o{ response_answers : includes
```

---

## 8 tables

| Table | Role |
|-------|------|
| `outlets` | Supermarket stores |
| `merchandisers` | Staff who log in and run surveys |
| `surveys` | Questionnaire templates (unlimited) |
| `questions` | Questions inside a survey |
| `answer_options` | Choices A/B/C… per question |
| `respondents` | Customer being interviewed |
| `survey_responses` | One finished survey session |
| `response_answers` | One selected option per question |

**Extra respondent fields:** gender, occupation, income_range, residence_area, email, phone

---

## Key relationships

```
outlets → merchandisers → survey_responses ← respondents
surveys → questions → answer_options
survey_responses → response_answers
```

---

## UNIQUE constraints

| Table | Unique field(s) | Why |
|-------|-----------------|-----|
| `outlets` | `code` | One code per store (e.g. OUT-001) |
| `merchandisers` | `username` | Login name cannot duplicate |
| `answer_options` | `(question_id, option_key)` | One A/B/C per question |
| `response_answers` | `(survey_response_id, question_id)` | One answer per question per submit |

Every table also has unique `id` (primary key).

---

## Indexes

| Index | Table | Columns | Why |
|-------|-------|---------|-----|
| `IX_survey_responses_survey_id` | `survey_responses` | survey_id | Foreign key (kept alongside composite) |
| `IX_survey_responses_survey_id_survey_date_outlet_id` | `survey_responses` | survey_id, survey_date, outlet_id | Report date filters |
| `IX_questions_survey_id` | `questions` | survey_id | Load questions (Task 5) |
| `uq_response_question` | `response_answers` | survey_response_id, question_id | One answer per question |
| `uq_question_option_key` | `answer_options` | question_id, option_key | One A/B/C per question |
| FK indexes | various | foreign keys | Auto-created by EF |
