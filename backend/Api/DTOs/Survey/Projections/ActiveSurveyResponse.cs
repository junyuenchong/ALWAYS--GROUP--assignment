namespace Api.DTOs.Survey.Projections;

/* One row in GET /api/surveys cursor list */
public record ActiveSurveyResponse(int Id, string Title, string? Description, int QuestionCount);
