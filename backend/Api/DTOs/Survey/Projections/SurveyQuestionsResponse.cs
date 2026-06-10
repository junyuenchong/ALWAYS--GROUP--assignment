using Api.DTOs.Common;

namespace Api.DTOs.Survey.Projections;

/*
 * GET /api/surveys/{id}/questions response.
 * Totals are fixed; Questions array is cursor-paginated.
 */
public record SurveyQuestionsResponse(
    int SurveyId,
    string Title,
    int TotalQuestions,
    int TotalRequiredQuestions,
    CursorPageResponse<QuestionResponse> Questions);
