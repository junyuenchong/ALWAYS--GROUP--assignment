using Api.DTOs.Common;

namespace Api.DTOs.Report.Projections;

/*
 * GET /api/reports/survey-summary response.
 * Aggregated counts per question/option for charts on the reports screen.
 */
public record SurveySummaryResponse(
    int SurveyId,
    string SurveyTitle,
    int TotalResponses,
    DateOnly? DateFrom,
    DateOnly? DateTo,
    int? OutletId,
    CursorPageResponse<QuestionSummaryResponse> Questions);

public record QuestionSummaryResponse(
    int QuestionId,
    int QuestionOrder,
    string QuestionText,
    List<OptionSummaryResponse> Options);

public record OptionSummaryResponse(
    string OptionKey,
    string OptionText,
    int ResponseCount,
    decimal Percentage);
