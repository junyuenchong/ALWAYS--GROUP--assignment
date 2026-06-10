using Application.Common;

namespace Application.Report.Models;

/*
 * Application-layer models for report queries (Task 5).
 * Api maps these to HTTP response DTOs.
 */

// Per-question answer breakdown for one survey
public record SurveySummaryResult(
    int SurveyId,
    string SurveyTitle,
    int TotalResponses,
    DateOnly? DateFrom,
    DateOnly? DateTo,
    int? OutletId,
    CursorPageResponse<QuestionSummaryResult> Questions);

public record QuestionSummaryResult(
    int QuestionId,
    int QuestionOrder,
    string QuestionText,
    List<OptionSummaryResult> Options);

public record OptionSummaryResult(
    string OptionKey,
    string OptionText,
    int ResponseCount,
    decimal Percentage);

// Merchandiser leaderboard with optional date/outlet filters
public record MerchandiserPerformanceResult(
    DateOnly? DateFrom,
    DateOnly? DateTo,
    int TotalSurveysCompleted,
    int ActiveMerchandisers,
    int OutletsCovered,
    CursorPageResponse<MerchandiserPerformanceRowResult> Rows);

public record MerchandiserPerformanceRowResult(
    int MerchandiserId,
    string MerchandiserName,
    int OutletId,
    string OutletCode,
    string OutletName,
    int SurveysCompleted,
    decimal? AvgRespondentAge);
