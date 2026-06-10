# Task 2: GUI Flow · Task 5: Code Module

Flutter mobile app + .NET API.

---

## Task 2 — GUI flow

### Assumptions

- Must log in first
- Mobile shows active surveys only (create surveys via API or Adminer)
- Fill respondent form before questions
- All required questions must be answered before submit

### Screen Map

| # | Screen | Route | Case study |
|---|--------|-------|------------|
| S1 | Splash | `/` | — |
| S2 | Login | `/login` | Req 6 |
| S3 | Home | `/home` | Req 5 |
| S4 | Survey List | `/surveys` | Req 1 |
| S5 | Respondent | `/respondent` | Req 3, 4 |
| S6 | Questionnaire | `/questions` | Req 2, **Task 5** |
| S7 | Review | `/review` | Submit |
| S8 | Success | `/success` | — |
| S9 | Reports | `/reports` | Task 3 |

### Navigation Flow

```mermaid
flowchart TD
    Splash --> Login
    Login --> Home
    Home --> SurveyList
    SurveyList --> Respondent
    Respondent --> Questionnaire
    Questionnaire --> Review
    Review -->|POST /api/survey-responses| Success
    Success --> Home
    Home --> Reports
```

**Router:** `mobile/lib/app/router.dart`

---

## Screen wireframes

Each box below is one phone screen in the Flutter app.

### S1 — Splash

```
        ┌───────────────────────┐
        │░░░░░░░░░░░░░░░░░░░░░░░│
        │░░                   ░░│
        │░░    ┌─────────┐    ░░│
        │░░    │  🏪      │    ░░│
        │░░    └─────────┘    ░░│
        │░░                   ░░│
        │░░ Supermarket       ░░│
        │░░ Survey System     ░░│
        │░░                   ░░│
        │░░    ◠ ◡ ◠          ░░│  ← loading
        │░░░░░░░░░░░░░░░░░░░░░░░│
        └───────────────────────┘
```

---

### S2 — Login (Req 6)

```
        ┌───────────────────────┐
        │                       │
        │         🏪            │
        │ Supermarket Survey    │
        │   Merchandiser Login  │
        │                       │
        │ ┌───────────────────┐ │
        │ │ 👤 Username       │ │
        │ └───────────────────┘ │
        │ ┌───────────────────┐ │
        │ │ 🔒 Password    •••│ │
        │ └───────────────────┘ │
        │                       │
        │  ⚠ Incorrect password │  ← error (if any)
        │                       │
        │ ┌───────────────────┐ │
        │ │      LOGIN        │ │
        │ └───────────────────┘ │
        │                       │
        └───────────────────────┘
```

---

### S3 — Home (Req 5)

```
        ┌───────────────────────┐
        │ Dashboard        ⎋  │
        ├───────────────────────┤
        │ ┌───────────────────┐ │
        │ │ Welcome, Alice Tan│ │
        │ │ 🏪 Central Mall   │ │  ← merchandiser + outlet
        │ │    Supermarket    │ │
        │ └───────────────────┘ │
        │                       │
        │ ┌───────────────────┐ │
        │ │  📋 Start Survey  │ │
        │ └───────────────────┘ │
        │ ┌───────────────────┐ │
        │ │  📊 View Reports  │ │
        │ └───────────────────┘ │
        │                       │
        └───────────────────────┘
```

---

### S4 — Survey List (Req 1)

```
        ┌───────────────────────┐
        │ ← Active Surveys      │
        ├───────────────────────┤
        │ ┌───────────────────┐ │
        │ │ Customer Product  │ │
        │ │ Preference Survey │ │
        │ │ 3 questions    ▶  │ │
        │ └───────────────────┘ │
        │ ┌───────────────────┐ │
        │ │ Shopping Freq.    │ │
        │ │ Study          ▶  │ │
        │ └───────────────────┘ │
        │                       │
        │      ↓ pull refresh   │
        └───────────────────────┘
```

---

### S5 — Respondent Info (Req 3, 4)

```
        ┌───────────────────────┐
        │ ← Respondent Details  │
        ├───────────────────────┤
        │ Full Name *           │
        │ ┌───────────────────┐ │
        │ │ John Doe          │ │
        │ └───────────────────┘ │
        │ Age        Gender ▼   │
        │ ┌────┐ ┌────────────┐ │
        │ │ 28 │ │ Male       │ │
        │ └────┘ └────────────┘ │
        │ Occupation            │
        │ Income Range      ▼   │
        │ Residence Area        │
        │ Phone / Email         │
        │ Survey Date  📅       │
        │ Outlet *          ▼   │  ← Req 4
        │ │ Central Mall      │ │
        │                       │
        │ ┌───────────────────┐ │
        │ │  NEXT: Questions  │ │
        │ └───────────────────┘ │
        └───────────────────────┘
```

---

### S6 — Questionnaire (Req 2 · Task 5) ★

```
        ┌───────────────────────┐
        │ ← Questionnaire       │
        ├───────────────────────┤
        │▓ Customer Product     │  ← green header
        │▓ Pref. Survey          │
        │▓ Required: 2/3        │
        ├───────────────────────┤
        │ ┌───────────────────┐ │
        │ │ Q1  Do you like   │ │
        │ │ to eat chocolate? │ │
        │ │                   │ │
        │ │  ● A. Yes         │ │  ← RadioListTile
        │ │  ○ B. No          │ │
        │ └───────────────────┘ │
        │ ┌───────────────────┐ │
        │ │ Q2  How often do  │ │
        │ │ you shop here?    │ │
        │ │  ○ A. Daily       │ │
        │ │  ● B. Weekly      │ │
        │ │  ○ C. Monthly     │ │
        │ │  ○ D. Rarely      │ │
        │ └───────────────────┘ │
        │ ┌───────────────────┐ │
        │ │   REVIEW ANSWERS  │ │
        │ └───────────────────┘ │
        └───────────────────────┘
```

---

### S7 — Review & Submit

```
        ┌───────────────────────┐
        │ ← Review & Submit       │
        ├───────────────────────┤
        │ Respondent: John Doe  │
        │ Outlet: Central Mall  │
        │ Date: 2026-06-08      │
        ├───────────────────────┤
        │ Q1  A. Yes            │
        │ Q2  B. Weekly         │
        │ Q3  C. Snacks         │
        ├───────────────────────┤
        │ Notes (optional)      │
        │ ┌───────────────────┐ │
        │ │                   │ │
        │ └───────────────────┘ │
        │ ┌───────────────────┐ │
        │ │  SUBMIT SURVEY    │ │
        │ └───────────────────┘ │
        └───────────────────────┘
              │
              ▼ POST /api/survey-responses
```

---

### S8 — Success

```
        ┌───────────────────────┐
        │                       │
        │         ✓             │
        │  Survey Submitted!    │
        │                       │
        │   Response ID: #42    │
        │                       │
        │ ┌───────────────────┐ │
        │ │   Back to Home    │ │
        │ └───────────────────┘ │
        │ ┌───────────────────┐ │
        │ │  Start Another    │ │
        │ └───────────────────┘ │
        │                       │
        └───────────────────────┘
```

---

### S9 — Reports (Task 3)

```
        ┌───────────────────────┐
        │ ← Survey Reports      │
        ├───────────────────────┤
        │ ▼ Customer Product    │
        │   Preference Survey   │
        │ ┌───────────────────┐ │
        │ │ Q1 Chocolate?     │ │
        │ │ A.Yes ████ 73%    │ │  ← progress bars
        │ │ B.No  ██   27%    │ │
        │ ├───────────────────┤ │
        │ │ Q2 Shop freq?     │ │
        │ │ A.Daily    18%    │ │
        │ │ B.Weekly   48%    │ │
        │ └───────────────────┘ │
        │     [ Load more ]     │
        └───────────────────────┘
```

---

## Full Journey (Visual)

```
  S1        S2         S3          S4           S5
 Splash → Login  →   Home   →  Survey List → Respondent
                                              │
  S9        S8         S7          S6          │
Reports ← Success ← Review ← Questionnaire ←──┘
```

---

## Task 5 — Display Questions & Answers

### Data Flow

```
GET /api/surveys/{id}/questions  →  JSON questions + options[]
Flutter QuestionnairePage (S6)     →  RadioListTile per option
POST /api/survey-responses       →  save selections
```

### SQL

```sql
SELECT q.id, q.question_text, q.question_order, q.is_required,
       ao.id AS answer_option_id, ao.option_key, ao.option_text
FROM questions q
JOIN answer_options ao ON ao.question_id = q.id
WHERE q.survey_id = @survey_id
ORDER BY q.question_order, ao.option_order;
```

### Code

| Layer | Location |
|-------|----------|
| C# handler | `backend/Application/Survey/CQRS/Queries/GetSurveyQuestions/` |
| API | `GET /api/surveys/{id}/questions` |
| Flutter | `questionnaire_page.dart` |
| State | `surveyQuestionsProvider`, `answerSelectionProvider` |

### API JSON (example)

```json
{
  "surveyId": 1,
  "title": "Customer Product Preference Survey",
  "totalQuestions": 3,
  "questions": {
    "items": [
      {
        "questionText": "Do you like to eat chocolate?",
        "options": [
          { "optionKey": "A", "optionText": "Yes" },
          { "optionKey": "B", "optionText": "No" }
        ]
      }
    ]
  }
}
```
