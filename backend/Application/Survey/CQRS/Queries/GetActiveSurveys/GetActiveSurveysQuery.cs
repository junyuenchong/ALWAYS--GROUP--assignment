using Application.Common;
using Application.Survey.Models;
using MediatR;

namespace Application.Survey.CQRS.Queries.GetActiveSurveys;

/* Mobile survey list — active surveys with cursor pagination */
public record GetActiveSurveysQuery(CursorPageRequest Page)
    : IRequest<CursorPageResponse<ActiveSurveyResult>>;
