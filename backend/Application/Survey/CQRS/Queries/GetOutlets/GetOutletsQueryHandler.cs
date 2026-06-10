using Application.Common;
using Application.Interfaces;
using Application.Survey.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Survey.CQRS.Queries.GetOutlets;

/*
 * Returns outlets sorted by name for the submit-survey dropdown.
 */
public class GetOutletsQueryHandler(IApplicationDbContext db)
    : IRequestHandler<GetOutletsQuery, CursorPageResponse<OutletResult>>
{
    public async Task<CursorPageResponse<OutletResult>> Handle(
        GetOutletsQuery query, CancellationToken cancellationToken)
    {
        var limit = CursorPagination.NormalizeLimit(query.Page.Limit);
        var q = db.Outlets.AsNoTracking();

        if (CursorKeys.TryParseOutlet(query.Page.Cursor, out var cursorName, out var cursorId))
        {
            q = q.Where(o =>
                string.Compare(o.Name, cursorName) > 0 ||
                (o.Name == cursorName && o.Id > cursorId));
        }

        var rows = await q
            .OrderBy(o => o.Name)
            .ThenBy(o => o.Id)
            .Take(limit + 1)
            .Select(o => new { o.Id, o.Code, o.Name, o.City })
            .ToListAsync(cancellationToken);

        var page = CursorPagination.BuildPage(rows, limit, r => CursorKeys.Outlet(r.Name, r.Id));
        var items = page.Items.Select(o => new OutletResult(o.Id, o.Code, o.Name, o.City)).ToList();
        return new CursorPageResponse<OutletResult>(items, page.NextCursor, page.HasMore, page.Limit);
    }
}
