namespace Domain.Entities;

using Domain.Entities;

/*
 * Shopper interviewed by the merchandiser — demographics captured per submission.
 */
public class Respondent
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public int? Age { get; set; }
    public string? Gender { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Occupation { get; set; }
    public string? IncomeRange { get; set; }
    public string? ResidenceArea { get; set; }
    public DateTime CreatedAt { get; set; }

    public ICollection<SurveyResponse> SurveyResponses { get; set; } = [];
}
