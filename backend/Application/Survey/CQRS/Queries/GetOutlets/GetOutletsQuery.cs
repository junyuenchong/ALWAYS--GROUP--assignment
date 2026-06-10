using Application.Common;
using Application.Survey.Models;
using MediatR;

namespace Application.Survey.CQRS.Queries.GetOutlets;

/* Outlet picker on mobile — cursor-paginated store list */
public record GetOutletsQuery(CursorPageRequest Page) : IRequest<CursorPageResponse<OutletResult>>;
