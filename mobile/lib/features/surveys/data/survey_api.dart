import 'package:flutter_riverpod/flutter_riverpod.dart';
import '../../../core/network/api_client.dart';
import '../../../shared/models/pagination_models.dart';
import 'models/survey_models.dart';

final surveyApiProvider = Provider<SurveyApi>((ref) {
  return SurveyApi(ref.watch(apiClientProvider));
});

/*
 * Survey API — list surveys, load questions, pick outlet, submit answers.
 * All list endpoints use cursor pagination from the backend.
 */
class SurveyApi {
  SurveyApi(this._client);

  final ApiClient _client;

  // Active surveys the merchandiser can start today
  Future<CursorPage<SurveyListItem>> getSurveys({
    CursorPageRequest page = const CursorPageRequest(),
  }) async {
    final data = await _client.get('/api/surveys', queryParameters: page.toQueryParams());
    return CursorPage.fromJson(data, SurveyListItem.fromJson);
  }

  /*
   * Task 5: questions load page by page.
   * Pass page.cursor from the previous response to fetch the next batch.
   */
  Future<SurveyQuestionsPage> getSurveyQuestions(
    int surveyId, {
    CursorPageRequest page = const CursorPageRequest(),
  }) async {
    final data = await _client.get(
      '/api/surveys/$surveyId/questions',
      queryParameters: page.toQueryParams(),
    );
    return SurveyQuestionsPage.fromJson(data);
  }

  // Outlets shown on the respondent form dropdown
  Future<CursorPage<Outlet>> getOutlets({
    CursorPageRequest page = const CursorPageRequest(),
  }) async {
    final data = await _client.get('/api/outlets', queryParameters: page.toQueryParams());
    return CursorPage.fromJson(data, Outlet.fromJson);
  }

  // Final submit — backend validates required questions server-side
  Future<int> submitSurveyResponse({
    required int surveyId,
    required int merchandiserId,
    required int outletId,
    required DateTime surveyDate,
    required RespondentFormData respondent,
    required Map<int, int> answers,
    String? notes,
  }) async {
    final data = await _client.post(
      '/api/survey-responses',
      data: {
        'surveyId': surveyId,
        'merchandiserId': merchandiserId,
        'outletId': outletId,
        // Backend expects yyyy-MM-dd
        'surveyDate':
            '${surveyDate.year}-${surveyDate.month.toString().padLeft(2, '0')}-${surveyDate.day.toString().padLeft(2, '0')}',
        'notes': notes,
        'respondent': respondent.toJson(),
        // questionId -> selected answerOptionId
        'answers': answers.entries
            .map((e) => {'questionId': e.key, 'answerOptionId': e.value})
            .toList(),
      },
    );
    return data['responseId'] as int;
  }
}
