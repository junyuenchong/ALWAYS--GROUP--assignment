using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Application.Interfaces;

/*
 * EF Core abstraction used by query/command handlers.
 * Implemented by AppDbContext in Infrastructure.
 */
public interface IApplicationDbContext
{
    DbSet<Outlet> Outlets { get; }
    DbSet<Merchandiser> Merchandisers { get; }
    DbSet<Domain.Entities.Survey> Surveys { get; }
    DbSet<Question> Questions { get; }
    DbSet<Option> Options { get; }
    DbSet<Respondent> Respondents { get; }
    DbSet<SurveyResponse> SurveyResponses { get; }
    DbSet<ResponseAnswer> ResponseAnswers { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
