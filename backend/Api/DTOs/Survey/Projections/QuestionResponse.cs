namespace Api.DTOs.Survey.Projections;

/* Single question with all answer options for the questionnaire UI */
public record QuestionResponse(
    int Id,
    string QuestionText,
    int QuestionOrder,
    bool IsRequired,
    List<OptionResponse> Options);
