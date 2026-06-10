namespace Api.DTOs.Survey.Projections;

/* One row in GET /api/outlets — used on respondent form */
public record OutletResponse(int Id, string Code, string Name, string City);
