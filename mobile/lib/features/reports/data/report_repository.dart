import 'package:flutter_riverpod/flutter_riverpod.dart';
import '../../../shared/models/pagination_models.dart';
import 'models/report_models.dart';
import 'report_api.dart';

final reportRepositoryProvider = Provider<ReportRepository>((ref) {
  return ReportRepository(ref.watch(reportApiProvider));
});

/*
 * Report repository — used by the reports page to load summary data.
 */
class ReportRepository {
  ReportRepository(this._api);

  final ReportApi _api;

  Future<SurveySummaryReport> getSurveySummary(
    int surveyId, {
    CursorPageRequest page = const CursorPageRequest(),
  }) =>
      _api.getSurveySummary(surveyId, page: page);
}
