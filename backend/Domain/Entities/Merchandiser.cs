namespace Domain.Entities;

using Domain.Entities;

/*
 * Field staff who log in on mobile and submit surveys at outlets.
 * Password is stored as a hash, never plain text.
 */
public class Merchandiser
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public int Age { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public int AssignedOutletId { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }

    public Outlet AssignedOutlet { get; set; } = null!;
    public ICollection<Survey> SurveysCreated { get; set; } = [];
    public ICollection<SurveyResponse> SurveyResponses { get; set; } = [];
}
