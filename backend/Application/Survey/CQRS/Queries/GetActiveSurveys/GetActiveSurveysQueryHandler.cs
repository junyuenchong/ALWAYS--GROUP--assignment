using Application.Common;
using Application.Interfaces;
using Application.Survey.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Survey.CQRS.Queries.GetActiveSurveys;

/*
 * Returns paginated active surveys ordered by newest first.
 * Cursor = createdAt + id so stable ordering when timestamps collide.
 */
public class GetActiveSurveysQueryHandler(IApplicationDbContext db)
    : IRequestHandler<GetActiveSurveysQuery, CursorPageResponse<ActiveSurveyResult>>
{
    public async Task<CursorPageResponse<ActiveSurveyResult>> Handle(
        GetActiveSurveysQuery query, CancellationToken cancellationToken)
    {
        var limit = CursorPagination.NormalizeLimit(query.Page.Limit);
        var q = db.Surveys.AsNoTracking().Where(s => s.IsActive);

        // Resume after last item from previous page
        if (CursorKeys.TryParseSurvey(query.Page.Cursor, out var cursorCreatedAt, out var cursorId))
        {
            q = q.Where(s =>
                s.CreatedAt < cursorCreatedAt ||
                (s.CreatedAt == cursorCreatedAt && s.Id < cursorId));
        }

        var rows = await q
            .OrderByDescending(s => s.CreatedAt)
            .ThenByDescending(s => s.Id)
            .Take(limit + 1)
            .Select(s => new { s.Id, s.Title, s.Description, QuestionCount = s.Questions.Count, s.CreatedAt })
            .ToListAsync(cancellationToken);

        var page = CursorPagination.BuildPage(rows, limit, r => CursorKeys.Survey(r.CreatedAt, r.Id));
        var items = page.Items
            .Select(s => new ActiveSurveyResult(s.Id, s.Title, s.Description, s.QuestionCount))
            .ToList();

        return new CursorPageResponse<ActiveSurveyResult>(items, page.NextCursor, page.HasMore, page.Limit);
    }
}
