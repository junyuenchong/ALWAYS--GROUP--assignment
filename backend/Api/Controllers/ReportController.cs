using Api.Common;
using Api.Mappings.Report;
using Application.Common;
using Application.Report.CQRS.Queries.GetMerchandiserPerformance;
using Application.Report.CQRS.Queries.GetSurveySummary;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

/*
 * Report feature — aggregated survey stats for managers and merchandisers.
 * Both endpoints support optional date/outlet filters and cursor pagination.
 */
[ApiController]
[Route("api/reports")]
public class ReportController(IMediator mediator) : ControllerBase
{
    /*
     * GET /api/reports/survey-summary?surveyId=...
     * Per-question response counts and option percentages for one survey.
     * Questions inside the report are cursor-paginated.
     */
    [HttpGet("survey-summary")]
    public async Task<IActionResult> GetSurveySummary(
        [FromQuery] int surveyId,
        [FromQuery] int? outletId,
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        [FromQuery] string? cursor,
        [FromQuery] int? limit,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new GetSurveySummaryQuery(surveyId, outletId, from, to,
                new CursorPageRequest(cursor, limit ?? CursorPaginationDefaults.DefaultLimit)),
            cancellationToken);

        // Survey not found or has no report data for the given filters
        return result is null
            ? NotFound(new ApiErrorResponse(ApiErrorMessages.ReportNotFound))
            : Ok(result.ToProjection());
    }

    /*
     * GET /api/reports/merchandiser-performance
     * How many surveys each merchandiser completed, optionally filtered by outlet/date.
     */
    [HttpGet("merchandiser-performance")]
    public async Task<IActionResult> GetMerchandiserPerformance(
        [FromQuery] int? outletId,
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        [FromQuery] string? cursor,
        [FromQuery] int? limit,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new GetMerchandiserPerformanceQuery(outletId, from, to,
                new CursorPageRequest(cursor, limit ?? CursorPaginationDefaults.DefaultLimit)),
            cancellationToken);
        return Ok(result.ToProjection());
    }
}
