import 'package:flutter_riverpod/flutter_riverpod.dart';
import '../../../shared/models/pagination_models.dart';
import 'models/survey_models.dart';
import 'survey_api.dart';

final surveyRepositoryProvider = Provider<SurveyRepository>((ref) {
  return SurveyRepository(ref.watch(surveyApiProvider));
});

/*
 * Survey repository — single entry point for the survey flow screens.
 * Keeps API details out of presentation/providers.
 */
class SurveyRepository {
  SurveyRepository(this._api);

  final SurveyApi _api;

  Future<CursorPage<SurveyListItem>> getSurveys({CursorPageRequest page = const CursorPageRequest()}) =>
      _api.getSurveys(page: page);

  Future<SurveyQuestionsPage> getSurveyQuestions(int surveyId, {CursorPageRequest page = const CursorPageRequest()}) =>
      _api.getSurveyQuestions(surveyId, page: page);

  Future<CursorPage<Outlet>> getOutlets({CursorPageRequest page = const CursorPageRequest()}) =>
      _api.getOutlets(page: page);

  Future<int> submitSurveyResponse({
    required int surveyId,
    required int merchandiserId,
    required int outletId,
    required DateTime surveyDate,
    required RespondentFormData respondent,
    required Map<int, int> answers,
    String? notes,
  }) =>
      _api.submitSurveyResponse(
        surveyId: surveyId,
        merchandiserId: merchandiserId,
        outletId: outletId,
        surveyDate: surveyDate,
        respondent: respondent,
        answers: answers,
        notes: notes,
      );
}
