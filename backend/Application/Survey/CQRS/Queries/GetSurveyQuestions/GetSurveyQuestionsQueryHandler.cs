using Application.Common;
using Application.Interfaces;
using Application.Survey.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Survey.CQRS.Queries.GetSurveyQuestions;

/*
 * Loads survey header + paginated questions with nested options.
 * Returns null if survey does not exist or is inactive.
 */
public class GetSurveyQuestionsQueryHandler(IApplicationDbContext db)
    : IRequestHandler<GetSurveyQuestionsQuery, SurveyQuestionsResult?>
{
    public async Task<SurveyQuestionsResult?> Handle(
        GetSurveyQuestionsQuery query, CancellationToken cancellationToken)
    {
        var limit = CursorPagination.NormalizeLimit(query.Page.Limit);

        var header = await db.Surveys
            .AsNoTracking()
            .Where(s => s.Id == query.SurveyId && s.IsActive)
            .Select(s => new { s.Id, s.Title })
            .FirstOrDefaultAsync(cancellationToken);

        if (header is null) return null;

        // Totals help mobile show progress bar before all pages load
        var totalQuestions = await db.Questions.AsNoTracking()
            .CountAsync(q => q.SurveyId == query.SurveyId, cancellationToken);
        var totalRequired = await db.Questions.AsNoTracking()
            .CountAsync(q => q.SurveyId == query.SurveyId && q.IsRequired, cancellationToken);

        var q = db.Questions.AsNoTracking().Where(x => x.SurveyId == query.SurveyId);

        if (CursorKeys.TryParseQuestion(query.Page.Cursor, out var cursorOrder, out var cursorId))
        {
            q = q.Where(x =>
                x.QuestionOrder > cursorOrder ||
                (x.QuestionOrder == cursorOrder && x.Id > cursorId));
        }

        var rows = await q
            .OrderBy(x => x.QuestionOrder)
            .ThenBy(x => x.Id)
            .Take(limit + 1)
            .Select(x => new
            {
                x.Id,
                x.QuestionText,
                x.QuestionOrder,
                x.IsRequired,
                Options = x.Options
                    .OrderBy(o => o.OptionOrder)
                    .Select(o => new OptionResult(o.Id, o.OptionKey, o.OptionText, o.OptionOrder))
                    .ToList()
            })
            .ToListAsync(cancellationToken);

        var page = CursorPagination.BuildPage(rows, limit, r => CursorKeys.Question(r.QuestionOrder, r.Id));
        var questions = page.Items
            .Select(x => new QuestionResult(x.Id, x.QuestionText, x.QuestionOrder, x.IsRequired, x.Options))
            .ToList();

        return new SurveyQuestionsResult(
            header.Id,
            header.Title,
            totalQuestions,
            totalRequired,
            new CursorPageResponse<QuestionResult>(questions, page.NextCursor, page.HasMore, page.Limit));
    }
}
