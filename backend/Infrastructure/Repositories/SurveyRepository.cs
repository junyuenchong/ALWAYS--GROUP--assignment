using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

/*
 * Persists new survey aggregates (survey + questions + options).
 * Used by CreateSurveyCommandHandler.
 */
public class SurveyRepository(AppDbContext db) : ISurveyRepository
{
    public async Task AddAsync(Survey survey, CancellationToken cancellationToken = default) =>
        await db.Surveys.AddAsync(survey, cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        db.SaveChangesAsync(cancellationToken);
}
