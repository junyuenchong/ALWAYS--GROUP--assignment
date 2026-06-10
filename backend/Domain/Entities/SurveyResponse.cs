namespace Domain.Entities;

using Domain.Entities;

/*
 * One completed survey session — links survey, respondent, merchandiser, outlet, and answers.
 * Created when mobile POSTs /api/survey-responses.
 */
public class SurveyResponse
{
    public int Id { get; set; }
    public int SurveyId { get; set; }
    public int RespondentId { get; set; }
    public int MerchandiserId { get; set; }
    public int OutletId { get; set; }
    public DateOnly SurveyDate { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }

    public Survey Survey { get; set; } = null!;
    public Respondent Respondent { get; set; } = null!;
    public Merchandiser Merchandiser { get; set; } = null!;
    public Outlet Outlet { get; set; } = null!;
    public ICollection<ResponseAnswer> ResponseAnswers { get; set; } = [];
}
