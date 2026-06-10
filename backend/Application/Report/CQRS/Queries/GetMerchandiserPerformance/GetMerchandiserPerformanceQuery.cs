using Application.Common;
using Application.Report.Models;
using MediatR;

namespace Application.Report.CQRS.Queries.GetMerchandiserPerformance;

/* Dashboard — surveys completed per merchandiser per outlet */
public record GetMerchandiserPerformanceQuery(
    int? OutletId,
    DateOnly? From,
    DateOnly? To,
    CursorPageRequest Page) : IRequest<MerchandiserPerformanceResult>;
