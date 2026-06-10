using Api.DTOs.Common;

namespace Api.DTOs.Report.Projections;

/*
 * GET /api/reports/merchandiser-performance response.
 * Shows how many surveys each merchandiser completed per outlet.
 */
public record MerchandiserPerformanceResponse(
    DateOnly? DateFrom,
    DateOnly? DateTo,
    int TotalSurveysCompleted,
    int ActiveMerchandisers,
    int OutletsCovered,
    CursorPageResponse<MerchandiserPerformanceRowResponse> Rows);

public record MerchandiserPerformanceRowResponse(
    int MerchandiserId,
    string MerchandiserName,
    int OutletId,
    string OutletCode,
    string OutletName,
    int SurveysCompleted,
    decimal? AvgRespondentAge);
