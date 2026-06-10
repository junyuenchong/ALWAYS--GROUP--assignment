using Application.Common;
using Application.Interfaces;
using Application.Report.Models;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Report.CQRS.Queries.GetMerchandiserPerformance;

/*
 * Groups completed surveys by merchandiser + outlet.
 * Full aggregate runs in SQL; cursor slices the sorted in-memory result.
 */
public class GetMerchandiserPerformanceQueryHandler(IApplicationDbContext db)
    : IRequestHandler<GetMerchandiserPerformanceQuery, MerchandiserPerformanceResult>
{
    public async Task<MerchandiserPerformanceResult> Handle(
        GetMerchandiserPerformanceQuery query, CancellationToken cancellationToken)
    {
        var limit = CursorPagination.NormalizeLimit(query.Page.Limit);
        var q = ApplyFilters(db.SurveyResponses.AsNoTracking(), query.OutletId, query.From, query.To);

        var allRows = await q
            .GroupBy(sr => new
            {
                sr.MerchandiserId,
                sr.Merchandiser.FullName,
                sr.OutletId,
                sr.Outlet.Code,
                sr.Outlet.Name
            })
            .Select(g => new MerchandiserPerformanceRowResult(
                g.Key.MerchandiserId,
                g.Key.FullName,
                g.Key.OutletId,
                g.Key.Code,
                g.Key.Name,
                g.Count(),
                g.Average(x => (decimal?)x.Respondent.Age)))
            .OrderByDescending(r => r.SurveysCompleted)
            .ThenBy(r => r.MerchandiserId)
            .ThenBy(r => r.OutletId)
            .ToListAsync(cancellationToken);

        var page = CursorPagination.SliceOrdered(
            allRows, query.Page.Cursor, limit,
            r => CursorKeys.Performance(r.SurveysCompleted, r.MerchandiserId, r.OutletId));

        return new MerchandiserPerformanceResult(
            query.From,
            query.To,
            allRows.Sum(r => r.SurveysCompleted),
            allRows.Select(r => r.MerchandiserId).Distinct().Count(),
            allRows.Select(r => r.OutletId).Distinct().Count(),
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
