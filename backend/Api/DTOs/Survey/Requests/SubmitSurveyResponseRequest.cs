namespace Api.DTOs.Survey.Requests;

/*
 * POST /api/survey-responses — full mobile submit payload.
 * Includes merchandiser/outlet context, respondent profile, and all answers.
 */
public record SubmitSurveyResponseRequest(
    int SurveyId,
    int MerchandiserId,
    int OutletId,
    DateOnly SurveyDate,
    string? Notes,
    RespondentRequest Respondent,
    List<AnswerSubmissionRequest> Answers);

/* Customer interviewed at the supermarket */
public record RespondentRequest(
    string FullName,
    int? Age,
    string? Gender,
    string? Email,
    string? Phone,
    string? Occupation,
    string? IncomeRange,
    string? ResidenceArea);

/* One selected option per question */
public record AnswerSubmissionRequest(int QuestionId, int AnswerOptionId);
