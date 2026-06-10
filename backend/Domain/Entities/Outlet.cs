namespace Domain.Entities;

using Domain.Entities;

/*
 * Supermarket store where surveys are conducted.
 * Used in outlet picker and report filters.
 */
public class Outlet
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public ICollection<Merchandiser> Merchandisers { get; set; } = [];
    public ICollection<SurveyResponse> SurveyResponses { get; set; } = [];
}
