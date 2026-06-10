namespace Api.DTOs.Survey.Requests;

/* POST /api/surveys — create survey with nested questions and options */
public record CreateSurveyRequest(string Title, string? Description, List<CreateQuestionRequest> Questions);

public record CreateQuestionRequest(
    string QuestionText,
    int QuestionOrder,
    bool IsRequired,
    List<CreateOptionRequest> Options);

public record CreateOptionRequest(string OptionKey, string OptionText, int OptionOrder);
