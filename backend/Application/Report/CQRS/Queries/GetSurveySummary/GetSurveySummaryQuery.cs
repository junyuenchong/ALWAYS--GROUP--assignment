using Application.Common;
using Application.Report.Models;
using MediatR;

namespace Application.Report.CQRS.Queries.GetSurveySummary;

/* Dashboard — answer counts and % per option, filterable by outlet/date */
public record GetSurveySummaryQuery(
    int SurveyId,
    int? OutletId,
    DateOnly? From,
    DateOnly? To,
    CursorPageRequest Page) : IRequest<SurveySummaryResult?>;
