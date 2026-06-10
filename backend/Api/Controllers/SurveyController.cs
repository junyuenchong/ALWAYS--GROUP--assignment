using Api.Common;
using Api.DTOs.Survey.Requests;
using Api.Mappings.Common;
using Api.Mappings.Survey;
using Application.Common;
using Application.Survey.CQRS.Commands.CreateSurvey;
using Application.Survey.CQRS.Commands.SubmitSurveyResponse;
using Application.Survey.CQRS.Queries.GetActiveSurveys;
using Application.Survey.CQRS.Queries.GetOutlets;
using Application.Survey.CQRS.Queries.GetSurveyQuestions;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

/*
 * Survey feature — list surveys, load questions, pick outlets, submit responses.
 * Supports cursor pagination on all list endpoints (Task 5).
 */
[ApiController]
[Route("api")]
public class SurveyController(IMediator mediator) : ControllerBase
{
    /*
     * GET /api/surveys
     * Returns active surveys for the merchandiser home / survey list screen.
     */
    [HttpGet("surveys")]
    public async Task<IActionResult> GetActiveSurveys(
        [FromQuery] string? cursor, [FromQuery] int? limit, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new GetActiveSurveysQuery(new CursorPageRequest(cursor, limit ?? CursorPaginationDefaults.DefaultLimit)),
            cancellationToken);
        return Ok(result.ToDto(r => r.ToProjection()));
    }

    /*
     * GET /api/surveys/{id}/questions
     * Paginated questions + answer options for the mobile questionnaire screen.
     * Client passes cursor from the previous page to load more.
     */
    [HttpGet("surveys/{id:int}/questions")]
    public async Task<IActionResult> GetSurveyQuestions(
        int id, [FromQuery] string? cursor, [FromQuery] int? limit, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new GetSurveyQuestionsQuery(id, new CursorPageRequest(cursor, limit ?? CursorPaginationDefaults.DefaultLimit)),
            cancellationToken);

        // Survey id does not exist or is not available
        return result is null
            ? NotFound(new ApiErrorResponse(ApiErrorMessages.SurveyNotFound))
            : Ok(result.ToProjection());
    }

    /*
     * GET /api/outlets
     * Paginated outlet list for the respondent form dropdown.
     */
    [HttpGet("outlets")]
    public async Task<IActionResult> GetOutlets(
        [FromQuery] string? cursor, [FromQuery] int? limit, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new GetOutletsQuery(new CursorPageRequest(cursor, limit ?? CursorPaginationDefaults.DefaultLimit)),
            cancellationToken);
        return Ok(result.ToDto(r => r.ToProjection()));
    }

    /*
     * POST /api/surveys
     * Admin/setup endpoint — create a new survey definition.
     */
    [HttpPost("surveys")]
    public async Task<IActionResult> CreateSurvey(
        [FromBody] CreateSurveyRequest request, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(request.ToCommand(null), cancellationToken);

        // Point client to the new survey's questions endpoint
        return Created($"/api/surveys/{result.Id}/questions", result.ToDto());
    }

    /*
     * POST /api/survey-responses
     * Final submit from mobile — saves respondent info, answers, and notes.
     * Server validates required questions; returns 400 when validation fails.
     */
    [HttpPost("survey-responses")]
    public async Task<IActionResult> SubmitSurveyResponse(
        [FromBody] SubmitSurveyResponseRequest request, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(request.ToCommand(), cancellationToken);

        // Handler returns null when survey/answers are invalid
        return result is null
            ? BadRequest(new ApiErrorResponse(ApiErrorMessages.InvalidSubmission))
            : Ok(result.ToDto());
    }
}
