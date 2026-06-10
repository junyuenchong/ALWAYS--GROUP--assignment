using Api.DTOs.Report.Projections;
using Api.Mappings.Common;
using Application.Report.Models;

namespace Api.Mappings.Report;

/*
 * Report feature mappings — survey summary and merchandiser performance projections.
 */
public static class ReportMappings
{
    public static SurveySummaryResponse ToProjection(this SurveySummaryResult r) =>
        new(r.SurveyId, r.SurveyTitle, r.TotalResponses, r.DateFrom, r.DateTo, r.OutletId,
            r.Questions.ToDto(q => new QuestionSummaryResponse(q.QuestionId, q.QuestionOrder, q.QuestionText,
                q.Options.Select(o => new OptionSummaryResponse(o.OptionKey, o.OptionText, o.ResponseCount, o.Percentage)).ToList())));

    public static MerchandiserPerformanceResponse ToProjection(this MerchandiserPerformanceResult r) =>
        new(r.DateFrom, r.DateTo, r.TotalSurveysCompleted, r.ActiveMerchandisers, r.OutletsCovered,
            r.Rows.ToDto(row => new MerchandiserPerformanceRowResponse(row.MerchandiserId, row.MerchandiserName,
                row.OutletId, row.OutletCode, row.OutletName, row.SurveysCompleted, row.AvgRespondentAge)));
}
