namespace Domain.Entities;

using Domain.Entities;

/*
 * One question inside a survey — ordered, may be required.
 * Each question has multiple answer options (A/B/C/D).
 */
public class Question
{
    public int Id { get; set; }
    public int SurveyId { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public int QuestionOrder { get; set; } = 1;
    public bool IsRequired { get; set; } = true;
    public DateTime CreatedAt { get; set; }

    public Survey Survey { get; set; } = null!;
    public ICollection<Option> Options { get; set; } = [];
    public ICollection<ResponseAnswer> ResponseAnswers { get; set; } = [];
}
