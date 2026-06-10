namespace Api.DTOs.Survey.Responses;

/* Returned after POST /api/surveys — id used in Location header */
public record CreateSurveyResponse(int Id, string Title);
