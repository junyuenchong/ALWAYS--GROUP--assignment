namespace Domain.Entities;

using Domain.Entities;

/*
 * Single choice for a question — e.g. key "A", text "Yes".
 * Mobile submits OptionId when the shopper picks an answer.
 */
public class Option
{
    public int Id { get; set; }
    public int QuestionId { get; set; }
    public string OptionKey { get; set; } = string.Empty;
    public string OptionText { get; set; } = string.Empty;
    public int OptionOrder { get; set; } = 1;

    public Question Question { get; set; } = null!;
    public ICollection<ResponseAnswer> ResponseAnswers { get; set; } = [];
}
