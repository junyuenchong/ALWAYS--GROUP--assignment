namespace Domain.Entities;

using Domain.Entities;

/*
 * Survey template — title, active flag, and nested questions.
 * Merchandisers collect responses against an active survey.
 */
public class Survey
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public int? CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }

    public Merchandiser? Creator { get; set; }
    public ICollection<Question> Questions { get; set; } = [];
    public ICollection<SurveyResponse> SurveyResponses { get; set; } = [];
}
