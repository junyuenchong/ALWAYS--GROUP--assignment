# Postman API Test Examples

Manual API testing guide for the **Supermarket Survey System** backend.

**Base URL (local dev):** `http://127.0.0.1:5000`  
**Start API:** `cd backend && .\run-api.ps1`  
**Swagger UI:** [http://127.0.0.1:5000/swagger](http://127.0.0.1:5000/swagger)

---

## Postman setup

### Environment variables

Create a Postman **Environment** with these variables:

| Variable | Initial value | Notes |
|----------|---------------|-------|
| `baseUrl` | `http://127.0.0.1:5000` | Change if API runs on another host/port |
| `token` | *(empty)* | Set from login response (optional — API does not require auth header today) |
| `merchandiserId` | `1` | Seeded user **alice** |
| `outletId` | `1` | Alice's assigned outlet (Central Mall) |
| `surveyId` | `1` | Seeded survey |
| `questionId1` | `1` | From `GET /api/surveys/1/questions` |
| `optionId1` | `1` | First option of question 1 |
| `nextCursor` | *(empty)* | Copy from `nextCursor` in list responses |

### Common headers

| Header | Value | When |
|--------|-------|------|
| `Content-Type` | `application/json` | All `POST` requests with a body |
| `Accept` | `application/json` | Optional |

> **Auth note:** Login returns a JWT `token`, but endpoints are currently **open** (no `Authorization` header required). Store the token for future use if auth is enabled later.

### Seeded test data

| Item | Value |
|------|-------|
| Login | `alice` / `password123` |
| Merchandiser | Alice Tan → outlet **Central Mall Supermarket** |
| Survey | `Customer Product Preference Survey` (3 questions) |
| Outlets | `OUT-001` Central Mall · `OUT-002` North Point |

IDs are typically `1` on a fresh database. If unsure, call `GET /api/surveys` and `GET /api/surveys/1/questions` first.

---

## Recommended test order

```
1. GET  /health
2. GET  /health/ready
3. POST /api/auth/login
4. GET  /api/surveys
5. GET  /api/surveys/{surveyId}/questions
6. GET  /api/outlets
7. POST /api/survey-responses
8. GET  /api/reports/survey-summary
9. GET  /api/reports/merchandiser-performance
10. POST /api/surveys          (optional — create new survey)
```

---

## 1. Health — liveness

**GET** `{{baseUrl}}/health`

No body. No query params.

**Expected — 200 OK**

```json
{
  "status": "healthy"
}
```

---

## 2. Health — readiness (database)

**GET** `{{baseUrl}}/health/ready`

**Expected — 200 OK** (MySQL connected)

```json
{
  "status": "healthy",
  "database": "connected"
}
```

**Expected — 503** (database down)

```json
{
  "status": "unhealthy",
  "database": "disconnected"
}
```

---

## 3. Login

**POST** `{{baseUrl}}/api/auth/login`

**Headers:** `Content-Type: application/json`

**Body (raw JSON) — success**

```json
{
  "username": "alice",
  "password": "password123"
}
```

**Expected — 200 OK**

```json
{
  "merchandiserId": 1,
  "fullName": "Alice Tan",
  "assignedOutletId": 1,
  "assignedOutletName": "Central Mall Supermarket",
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

**Postman test script (optional)**

```javascript
if (pm.response.code === 200) {
  const body = pm.response.json();
  pm.environment.set("token", body.token);
  pm.environment.set("merchandiserId", body.merchandiserId);
  pm.environment.set("outletId", body.assignedOutletId);
}
```

---

### 3a. Login — wrong password

**POST** `{{baseUrl}}/api/auth/login`

```json
{
  "username": "alice",
  "password": "wrong"
}
```

**Expected — 401 Unauthorized**

```json
{
  "error": "Incorrect username or password. Please try again."
}
```

---

### 3b. Login — missing fields

**POST** `{{baseUrl}}/api/auth/login`

```json
{
  "username": "",
  "password": ""
}
```

**Expected — 400 Bad Request**

```json
{
  "error": "Please enter your username."
}
```

---

## 4. List active surveys

**GET** `{{baseUrl}}/api/surveys`

**Query params (optional)**

| Param | Example | Default | Max |
|-------|---------|---------|-----|
| `cursor` | `abc123` | — | Opaque token from previous page |
| `limit` | `20` | `20` | `100` |

**Example:** `{{baseUrl}}/api/surveys?limit=10`

**Expected — 200 OK**

```json
{
  "items": [
    {
      "id": 1,
      "title": "Customer Product Preference Survey",
      "description": "Understand product preferences and buying behavior",
      "questionCount": 3
    }
  ],
  "nextCursor": null,
  "hasMore": false,
  "limit": 20
}
```

**Pagination:** If `hasMore` is `true`, call again with `?cursor={{nextCursor}}`.

---

## 5. Get survey questions (Task 5)

**GET** `{{baseUrl}}/api/surveys/{{surveyId}}/questions`

**Example:** `{{baseUrl}}/api/surveys/1/questions?limit=5`

**Expected — 200 OK**

```json
{
  "surveyId": 1,
  "title": "Customer Product Preference Survey",
  "totalQuestions": 3,
  "totalRequiredQuestions": 3,
  "questions": {
    "items": [
      {
        "id": 1,
        "questionText": "Do you like to eat chocolate?",
        "questionOrder": 1,
        "isRequired": true,
        "options": [
          { "id": 1, "optionKey": "A", "optionText": "Yes", "optionOrder": 1 },
          { "id": 2, "optionKey": "B", "optionText": "No", "optionOrder": 2 }
        ]
      },
      {
        "id": 2,
        "questionText": "How often do you shop at this supermarket?",
        "questionOrder": 2,
        "isRequired": true,
        "options": [
          { "id": 3, "optionKey": "A", "optionText": "Daily", "optionOrder": 1 },
          { "id": 4, "optionKey": "B", "optionText": "Weekly", "optionOrder": 2 },
          { "id": 5, "optionKey": "C", "optionText": "Monthly", "optionOrder": 3 },
          { "id": 6, "optionKey": "D", "optionText": "Rarely", "optionOrder": 4 }
        ]
      },
      {
        "id": 3,
        "questionText": "Which product category do you buy most often?",
        "questionOrder": 3,
        "isRequired": true,
        "options": [
          { "id": 7, "optionKey": "A", "optionText": "Fresh Produce", "optionOrder": 1 },
          { "id": 8, "optionKey": "B", "optionText": "Dairy & Frozen", "optionOrder": 2 },
          { "id": 9, "optionKey": "C", "optionText": "Snacks & Beverages", "optionOrder": 3 },
          { "id": 10, "optionKey": "D", "optionText": "Household Items", "optionOrder": 4 }
        ]
      }
    ],
    "nextCursor": null,
    "hasMore": false,
    "limit": 20
  }
}
```

> Use `questions.items[].id` as `questionId` and `options[].id` as `answerOptionId` when submitting.

---

### 5a. Survey not found

**GET** `{{baseUrl}}/api/surveys/99999/questions`

**Expected — 404 Not Found**

```json
{
  "error": "This survey was not found or is no longer available."
}
```

---

## 6. List outlets

**GET** `{{baseUrl}}/api/outlets`

**Example:** `{{baseUrl}}/api/outlets?limit=10`

**Expected — 200 OK**

```json
{
  "items": [
    {
      "id": 1,
      "code": "OUT-001",
      "name": "Central Mall Supermarket",
      "city": "Kuala Lumpur"
    },
    {
      "id": 2,
      "code": "OUT-002",
      "name": "North Point Hypermarket",
      "city": "Penang"
    }
  ],
  "nextCursor": null,
  "hasMore": false,
  "limit": 20
}
```

---

## 7. Submit survey response

**POST** `{{baseUrl}}/api/survey-responses`

**Headers:** `Content-Type: application/json`

**Body — success** (IDs from seeded data + questions endpoint)

```json
{
  "surveyId": 1,
  "merchandiserId": 1,
  "outletId": 1,
  "surveyDate": "2026-06-08",
  "notes": "Respondent was friendly and completed quickly.",
  "respondent": {
    "fullName": "John Doe",
    "age": 35,
    "gender": "Male",
    "email": "john.doe@example.com",
    "phone": "60111222333",
    "occupation": "Engineer",
    "incomeRange": "RM 5000-8000",
    "residenceArea": "Petaling Jaya"
  },
  "answers": [
    { "questionId": 1, "answerOptionId": 1 },
    { "questionId": 2, "answerOptionId": 4 },
    { "questionId": 3, "answerOptionId": 9 }
  ]
}
```

| Field | Meaning |
|-------|---------|
| `surveyDate` | `YYYY-MM-DD` (ISO date) |
| `answers` | One entry per question; `answerOptionId` must belong to that question |

**Expected — 200 OK**

```json
{
  "responseId": 1,
  "message": "Survey response submitted successfully."
}
```

---

### 7a. Submit — missing required answers

**POST** `{{baseUrl}}/api/survey-responses`

```json
{
  "surveyId": 1,
  "merchandiserId": 1,
  "outletId": 1,
  "surveyDate": "2026-06-08",
  "notes": null,
  "respondent": {
    "fullName": "Jane Doe",
    "age": 28,
    "gender": "Female",
    "email": null,
    "phone": null,
    "occupation": null,
    "incomeRange": null,
    "residenceArea": null
  },
  "answers": [
    { "questionId": 1, "answerOptionId": 1 }
  ]
}
```

**Expected — 400 Bad Request**

```json
{
  "error": "Your answers could not be saved. Please make sure every required question is answered."
}
```

---

## 8. Report 1 — Survey summary

**GET** `{{baseUrl}}/api/reports/survey-summary`

**Query params**

| Param | Required | Example | Description |
|-------|----------|---------|-------------|
| `surveyId` | Yes | `1` | Survey to report on |
| `outletId` | No | `1` | Filter by outlet |
| `from` | No | `2026-01-01` | Start date (`YYYY-MM-DD`) |
| `to` | No | `2026-12-31` | End date (`YYYY-MM-DD`) |
| `cursor` | No | — | Pagination for questions in report |
| `limit` | No | `20` | Page size (max `100`) |

**Example**

```
{{baseUrl}}/api/reports/survey-summary?surveyId=1&from=2026-06-01&to=2026-06-30&limit=10
```

**Expected — 200 OK**

```json
{
  "surveyId": 1,
  "surveyTitle": "Customer Product Preference Survey",
  "totalResponses": 1,
  "dateFrom": "2026-06-01",
  "dateTo": "2026-06-30",
  "outletId": null,
  "questions": {
    "items": [
      {
        "questionId": 1,
        "questionOrder": 1,
        "questionText": "Do you like to eat chocolate?",
        "options": [
          {
            "optionKey": "A",
            "optionText": "Yes",
            "responseCount": 1,
            "percentage": 100.0
          },
          {
            "optionKey": "B",
            "optionText": "No",
            "responseCount": 0,
            "percentage": 0.0
          }
        ]
      }
    ],
    "nextCursor": null,
    "hasMore": false,
    "limit": 10
  }
}
```

---

### 8a. Report not found

**GET** `{{baseUrl}}/api/reports/survey-summary?surveyId=99999`

**Expected — 404 Not Found**

```json
{
  "error": "No report was found for this survey. Try a different survey or date range."
}
```

---

## 9. Report 2 — Merchandiser performance

**GET** `{{baseUrl}}/api/reports/merchandiser-performance`

**Query params**

| Param | Required | Example | Description |
|-------|----------|---------|-------------|
| `outletId` | No | `1` | Filter by outlet |
| `from` | No | `2026-06-01` | Start date |
| `to` | No | `2026-06-30` | End date |
| `cursor` | No | — | Pagination |
| `limit` | No | `20` | Page size |

**Example**

```
{{baseUrl}}/api/reports/merchandiser-performance?from=2026-06-01&to=2026-06-30
```

**Expected — 200 OK**

```json
{
  "dateFrom": "2026-06-01",
  "dateTo": "2026-06-30",
  "totalSurveysCompleted": 1,
  "activeMerchandisers": 1,
  "outletsCovered": 1,
  "rows": {
    "items": [
      {
        "merchandiserId": 1,
        "merchandiserName": "Alice Tan",
        "outletId": 1,
        "outletCode": "OUT-001",
        "outletName": "Central Mall Supermarket",
        "surveysCompleted": 1,
        "avgRespondentAge": 35.0
      }
    ],
    "nextCursor": null,
    "hasMore": false,
    "limit": 20
  }
}
```

---

## 10. Create survey (admin / setup)

**POST** `{{baseUrl}}/api/surveys`

**Headers:** `Content-Type: application/json`

**Body**

```json
{
  "title": "Weekend Promotion Feedback",
  "description": "Short survey about weekend promotions",
  "questions": [
    {
      "questionText": "Did you notice the weekend promotion?",
      "questionOrder": 1,
      "isRequired": true,
      "options": [
        { "optionKey": "A", "optionText": "Yes", "optionOrder": 1 },
        { "optionKey": "B", "optionText": "No", "optionOrder": 2 }
      ]
    },
    {
      "questionText": "How satisfied are you with the promotion?",
      "questionOrder": 2,
      "isRequired": true,
      "options": [
        { "optionKey": "A", "optionText": "Very satisfied", "optionOrder": 1 },
        { "optionKey": "B", "optionText": "Satisfied", "optionOrder": 2 },
        { "optionKey": "C", "optionText": "Neutral", "optionOrder": 3 },
        { "optionKey": "D", "optionText": "Dissatisfied", "optionOrder": 4 }
      ]
    }
  ]
}
```

**Expected — 201 Created**

```json
{
  "id": 2,
  "title": "Weekend Promotion Feedback"
}
```

**Location header:** `/api/surveys/2/questions`

Follow up with `GET {{baseUrl}}/api/surveys/2/questions` to load the new survey.

---

## API endpoint summary

| # | Method | Path | Auth | Description |
|---|--------|------|------|-------------|
| 1 | GET | `/health` | No | Liveness |
| 2 | GET | `/health/ready` | No | DB readiness |
| 3 | POST | `/api/auth/login` | No | Merchandiser login |
| 4 | GET | `/api/surveys` | No | Active surveys (cursor) |
| 5 | GET | `/api/surveys/{id}/questions` | No | Questions + options (cursor) |
| 6 | GET | `/api/outlets` | No | Outlets (cursor) |
| 7 | POST | `/api/survey-responses` | No | Submit answers |
| 8 | GET | `/api/reports/survey-summary` | No | Report 1 |
| 9 | GET | `/api/reports/merchandiser-performance` | No | Report 2 |
| 10 | POST | `/api/surveys` | No | Create survey |

---

## Error response format

All API errors use the same JSON shape:

```json
{
  "error": "Human-readable message"
}
```

| HTTP status | Typical cause |
|-------------|---------------|
| `400` | Validation failed, invalid submit, bad input |
| `401` | Wrong login credentials |
| `404` | Survey or report not found |
| `503` | Database not reachable (`/health/ready`) |
| `500` | Unexpected server error |

---

## Import into Postman (quick)

1. Open Postman → **Import** → **Raw text**
2. Create requests manually using the URLs and bodies above, **or**
3. Use Swagger: open `http://127.0.0.1:5000/swagger` → **Export** OpenAPI JSON → import into Postman

Set environment variable `baseUrl` = `http://127.0.0.1:5000` before running requests.
