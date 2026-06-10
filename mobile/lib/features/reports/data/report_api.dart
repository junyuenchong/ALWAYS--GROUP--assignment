import 'package:flutter_riverpod/flutter_riverpod.dart';
import '../../../core/network/api_client.dart';
import '../../../shared/models/pagination_models.dart';
import 'models/report_models.dart';

final reportApiProvider = Provider<ReportApi>((ref) {
  return ReportApi(ref.watch(apiClientProvider));
});

/*
 * Report API — fetches survey summary stats for the reports screen.
 * Shows response counts and option percentages per question.
 */
class ReportApi {
  ReportApi(this._client);

  final ApiClient _client;

  // surveyId is required; pagination applies to the questions inside the report
  Future<SurveySummaryReport> getSurveySummary(
    int surveyId, {
    CursorPageRequest page = const CursorPageRequest(),
  }) async {
    final data = await _client.get(
      '/api/reports/survey-summary',
      queryParameters: {
        ...page.toQueryParams(),
        'surveyId': surveyId,
      },
    );
    return SurveySummaryReport.fromJson(data);
  }
}
