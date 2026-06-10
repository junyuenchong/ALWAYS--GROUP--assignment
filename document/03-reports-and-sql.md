# Task 3: Reports · Task 4: SQL

Schema: [`database-init.sql`](database-init.sql)

**SQL parameters:** `@survey_id` · `@outlet_id` (optional) · `@date_from` · `@date_to`

---

## Report index (faster queries)

Reports filter `survey_responses` by survey, date range, and optional outlet. This composite index speeds those queries:

```sql
CREATE INDEX IX_survey_responses_survey_id_survey_date_outlet_id
    ON survey_responses (survey_id, survey_date, outlet_id);
```

| Column | Used for |
|--------|----------|
| `survey_id` | `= @survey_id` (Report 1) |
| `survey_date` | `BETWEEN @date_from AND @date_to` |
| `outlet_id` | `= @outlet_id` when filtered |

**Where defined:** `database-init.sql` · `SurveyResponseConfig.cs` · EF migration `AddSurveyResponseReportIndex`  
**Note:** Does not replace `IX_survey_responses_survey_id` (required by foreign key).

---

## Task 3 — Report designs

### Report 1: Survey summary by question

| | |
|---|---|
| **Shows** | Answer count and % per option |
| **Filters** | Survey, outlet, date range |
| **API** | `GET /api/reports/survey-summary?surveyId=&outletId=&from=&to=` |
| **Mobile** | `ReportsPage` — expandable cards + progress bars |

### Report 2: Merchandiser performance

| | |
|---|---|
| **Shows** | Surveys completed per merchandiser per outlet |
| **Filters** | Date range, outlet (optional) |
| **API** | `GET /api/reports/merchandiser-performance?outletId=&from=&to=` |

---

## Task 4 — SQL queries

### Report 1a — Total responses

```sql
SELECT COUNT(DISTINCT sr.id) AS total_responses
FROM survey_responses sr
WHERE sr.survey_id = @survey_id
  AND sr.survey_date BETWEEN @date_from AND @date_to
  AND (@outlet_id IS NULL OR sr.outlet_id = @outlet_id);
```

### Report 1b — Option distribution

```sql
SELECT
    q.question_order, q.question_text,
    ao.option_key, ao.option_text,
    COUNT(ra.id) AS response_count,
    ROUND(COUNT(ra.id) * 100.0 / NULLIF((
        SELECT COUNT(DISTINCT sr2.id) FROM survey_responses sr2
        WHERE sr2.survey_id = @survey_id
          AND sr2.survey_date BETWEEN @date_from AND @date_to
          AND (@outlet_id IS NULL OR sr2.outlet_id = @outlet_id)
    ), 0), 1) AS percentage
FROM questions q
INNER JOIN answer_options ao ON ao.question_id = q.id
LEFT JOIN response_answers ra ON ra.question_id = q.id AND ra.answer_option_id = ao.id
LEFT JOIN survey_responses sr ON sr.id = ra.survey_response_id
   AND sr.survey_id = @survey_id
   AND sr.survey_date BETWEEN @date_from AND @date_to
   AND (@outlet_id IS NULL OR sr.outlet_id = @outlet_id)
WHERE q.survey_id = @survey_id
GROUP BY q.id, q.question_order, q.question_text, ao.id, ao.option_key, ao.option_text, ao.option_order
ORDER BY q.question_order, ao.option_order;
```

### Report 2 — Performance by merchandiser

```sql
SELECT
    m.full_name AS merchandiser_name,
    o.name AS outlet_name,
    COUNT(sr.id) AS surveys_completed,
    ROUND(AVG(r.age), 1) AS avg_respondent_age
FROM survey_responses sr
INNER JOIN merchandisers m ON m.id = sr.merchandiser_id
INNER JOIN outlets o ON o.id = sr.outlet_id
INNER JOIN respondents r ON r.id = sr.respondent_id
WHERE sr.survey_date BETWEEN @date_from AND @date_to
  AND (@outlet_id IS NULL OR sr.outlet_id = @outlet_id)
GROUP BY m.id, m.full_name, o.id, o.name
ORDER BY surveys_completed DESC;
```

### Report 2 — Period totals

```sql
SELECT
    COUNT(sr.id) AS total_surveys_completed,
    COUNT(DISTINCT sr.merchandiser_id) AS active_merchandisers,
    COUNT(DISTINCT sr.outlet_id) AS outlets_covered
FROM survey_responses sr
WHERE sr.survey_date BETWEEN @date_from AND @date_to
  AND (@outlet_id IS NULL OR sr.outlet_id = @outlet_id);
```

### Task 5 — Load questions for UI

```sql
SELECT q.id, q.question_text, q.question_order, q.is_required,
       ao.id AS answer_option_id, ao.option_key, ao.option_text
FROM questions q
INNER JOIN answer_options ao ON ao.question_id = q.id
WHERE q.survey_id = @survey_id
ORDER BY q.question_order, ao.option_order;
```
