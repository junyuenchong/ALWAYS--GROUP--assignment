using Application.Common;
using Application.Interfaces;
using Application.Report.Models;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Report.CQRS.Queries.GetSurveySummary;

/*
 * Aggregates response counts per option for a survey.
 * Supports outlet + date range filters; questions are cursor-paginated.
 */
public class GetSurveySummaryQueryHandler(IApplicationDbContext db)
    : IRequestHandler<GetSurveySummaryQuery, SurveySummaryResult?>
{
    public async Task<SurveySummaryResult?> Handle(
        GetSurveySummaryQuery query, CancellationToken cancellationToken)
    {
        var limit = CursorPagination.NormalizeLimit(query.Page.Limit);

        var surveyHeader = await db.Surveys.AsNoTracking()
            .Where(s => s.Id == query.SurveyId)
            .Select(s => new { s.Id, s.Title })
            .FirstOrDefaultAsync(cancellationToken);
        if (surveyHeader is null) return null;

        var filtered = ApplyFilters(
            db.SurveyResponses.AsNoTracking().Where(sr => sr.SurveyId == query.SurveyId),
            query.OutletId, query.From, query.To);

        var totalResponses = await filtered.CountAsync(cancellationToken);

        // Count answers per option within the filtered response set
        var answerCounts = await (
            from ra in db.ResponseAnswers.AsNoTracking()
            join sr in filtered on ra.SurveyResponseId equals sr.Id
            group ra by ra.OptionId into g
            select new { OptionId = g.Key, Count = g.Count() }
        ).ToDictionaryAsync(x => x.OptionId, x => x.Count, cancellationToken);

        var questionQuery = db.Questions.AsNoTracking().Where(q => q.SurveyId == query.SurveyId);
        if (CursorKeys.TryParseQuestion(query.Page.Cursor, out var cursorOrder, out var cursorId))
        {
            questionQuery = questionQuery.Where(q =>
                q.QuestionOrder > cursorOrder ||
                (q.QuestionOrder == cursorOrder && q.Id > cursorId));
        }

        var questionRows = await questionQuery
            .OrderBy(q => q.QuestionOrder)
            .ThenBy(q => q.Id)
            .Take(limit + 1)
            .Select(q => new
            {
                q.Id,
                q.QuestionOrder,
                q.QuestionText,
                Options = q.Options
                    .OrderBy(o => o.OptionOrder)
                    .Select(o => new { o.Id, o.OptionKey, o.OptionText })
                    .ToList()
            })
            .ToListAsync(cancellationToken);

        var summaries = questionRows.Select(q => new QuestionSummaryResult(
            q.Id,
            q.QuestionOrder,
            q.QuestionText,
            q.Options.Select(o =>
            {
                var count = answerCounts.GetValueOrDefault(o.Id, 0);
                var pct = totalResponses > 0 ? Math.Round((decimal)count * 100m / totalResponses, 1) : 0m;
                return new OptionSummaryResult(o.OptionKey, o.OptionText, count, pct);
            }).ToList()
        )).ToList();

        var page = CursorPagination.BuildPage(summaries, limit, q => CursorKeys.Question(q.QuestionOrder, q.QuestionId));

        return new SurveySummaryResult(
            query.SurveyId,
            surveyHeader.Title,
            totalResponses,
            query.From,
            query.To,
            query.OutletId,
            page);
    }

    private static IQueryable<SurveyResponse> ApplyFilters(
        IQueryable<SurveyResponse> q, int? outletId, DateOnly? from, DateOnly? to)
    {
        if (outletId.HasValue) q = q.Where(sr => sr.OutletId == outletId.Value);
        if (from.HasValue) q = q.Where(sr => sr.SurveyDate >= from.Value);
        if (to.HasValue) q = q.Where(sr => sr.SurveyDate <= to.Value);
        return q;
    }
}
