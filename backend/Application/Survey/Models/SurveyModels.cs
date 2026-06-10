using Application.Common;

namespace Application.Survey.Models;

/*
 * Application-layer models for survey commands and queries.
 * Api layer maps these to/from HTTP DTOs.
 */

// --- Create survey ---
public record CreateSurveyInput(string Title, string? Description, List<CreateQuestionInput> Questions);

public record CreateQuestionInput(
    string QuestionText,
    int QuestionOrder,
    bool IsRequired,
    List<CreateOptionInput> Options);

public record CreateOptionInput(string OptionKey, string OptionText, int OptionOrder);

public record CreateSurveyResult(int Id, string Title);

// --- Submit response ---
public record SubmitSurveyInput(
    int SurveyId,
    int MerchandiserId,
    int OutletId,
    DateOnly SurveyDate,
    string? Notes,
    RespondentInput Respondent,
    List<AnswerSubmissionInput> Answers);

public record RespondentInput(
    string FullName,
    int? Age,
    string? Gender,
    string? Email,
    string? Phone,
    string? Occupation,
    string? IncomeRange,
    string? ResidenceArea);

public record AnswerSubmissionInput(int QuestionId, int AnswerOptionId);

public record SubmitSurveyResult(int ResponseId, string Message);

// --- Queries ---
public record ActiveSurveyResult(int Id, string Title, string? Description, int QuestionCount);

public record SurveyQuestionsResult(
    int SurveyId,
    string Title,
    int TotalQuestions,
    int TotalRequiredQuestions,
    CursorPageResponse<QuestionResult> Questions);

public record QuestionResult(
    int Id,
    string QuestionText,
    int QuestionOrder,
    bool IsRequired,
    List<OptionResult> Options);

public record OptionResult(int Id, string OptionKey, string OptionText, int OptionOrder);

public record OutletResult(int Id, string Code, string Name, string City);
