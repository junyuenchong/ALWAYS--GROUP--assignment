using Domain.Entities;

namespace Application.Interfaces;

/*
 * Write-side repository for survey aggregate creation.
 * Read queries use IApplicationDbContext directly.
 */
public interface ISurveyRepository
{
    Task AddAsync(Domain.Entities.Survey survey, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
