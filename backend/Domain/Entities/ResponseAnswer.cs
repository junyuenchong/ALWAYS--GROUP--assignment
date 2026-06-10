namespace Domain.Entities;

using Domain.Entities;

/*
 * Single answer row — one question, one chosen option, per survey response.
 * Unique per (response, question) so each question is answered at most once.
 */
public class ResponseAnswer
{
    public int Id { get; set; }
    public int SurveyResponseId { get; set; }
    public int QuestionId { get; set; }
    public int OptionId { get; set; }
    public DateTime CreatedAt { get; set; }

    public SurveyResponse SurveyResponse { get; set; } = null!;
    public Question Question { get; set; } = null!;
    public Option Option { get; set; } = null!;
}
