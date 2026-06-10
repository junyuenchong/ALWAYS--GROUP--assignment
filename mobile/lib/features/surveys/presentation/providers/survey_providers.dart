import 'package:flutter_riverpod/flutter_riverpod.dart';
import '../../../../shared/models/pagination_models.dart';
import '../../../../shared/providers/cursor_list_providers.dart';
import '../../data/models/survey_models.dart';
import '../../data/survey_repository.dart';

final surveyListProvider = StateNotifierProvider.autoDispose<
    CursorListNotifier<SurveyListItem>, CursorListState<SurveyListItem>>((ref) {
  final repo = ref.watch(surveyRepositoryProvider);
  return CursorListNotifier((page) => repo.getSurveys(page: page));
});

class SurveyQuestionsState {
  final String title;
  final int totalQuestions;
  final int totalRequiredQuestions;
  final CursorListState<Question> questions;

  const SurveyQuestionsState({
    this.title = '',
    this.totalQuestions = 0,
    this.totalRequiredQuestions = 0,
    this.questions = const CursorListState(isLoading: true),
  });
}

class SurveyQuestionsNotifier extends StateNotifier<SurveyQuestionsState> {
  SurveyQuestionsNotifier(this._repo, this.surveyId) : super(const SurveyQuestionsState()) {
    loadInitial();
  }

  final SurveyRepository _repo;
  final int surveyId;

  Future<void> refresh() => loadInitial();

  Future<void> loadInitial() async {
    if (state.questions.isLoading && state.questions.items.isNotEmpty) return;

    state = SurveyQuestionsState(
      questions: state.questions.copyWith(isLoading: true, clearError: true),
    );
    try {
      final page = await _repo.getSurveyQuestions(surveyId);
      state = SurveyQuestionsState(
        title: page.title,
        totalQuestions: page.totalQuestions,
        totalRequiredQuestions: page.totalRequiredQuestions,
        questions: CursorListState(
          items: page.questions.items,
          nextCursor: page.questions.nextCursor,
          hasMore: page.questions.hasMore,
        ),
      );
    } catch (e) {
      state = SurveyQuestionsState(
        questions: state.questions.copyWith(isLoading: false, error: e),
      );
    }
  }

  Future<void> loadMore() async {
    final q = state.questions;
    if (!q.hasMore || q.isLoadingMore || q.nextCursor == null) return;

    state = SurveyQuestionsState(
      title: state.title,
      questions: q.copyWith(isLoadingMore: true, clearError: true),
    );

    try {
      final page = await _repo.getSurveyQuestions(
        surveyId,
        page: CursorPageRequest(cursor: q.nextCursor),
      );
      state = SurveyQuestionsState(
        title: page.title,
        totalQuestions: page.totalQuestions,
        totalRequiredQuestions: page.totalRequiredQuestions,
        questions: CursorListState(
          items: [...q.items, ...page.questions.items],
          nextCursor: page.questions.nextCursor,
          hasMore: page.questions.hasMore,
        ),
      );
    } catch (e) {
      state = SurveyQuestionsState(
        title: state.title,
        questions: q.copyWith(isLoadingMore: false, error: e),
      );
    }
  }
}

final surveyQuestionsProvider = StateNotifierProvider.autoDispose.family<
    SurveyQuestionsNotifier, SurveyQuestionsState, int>((ref, surveyId) {
  return SurveyQuestionsNotifier(ref.watch(surveyRepositoryProvider), surveyId);
});

final outletsProvider = StateNotifierProvider.autoDispose<
    CursorListNotifier<Outlet>, CursorListState<Outlet>>((ref) {
  final repo = ref.watch(surveyRepositoryProvider);
  return CursorListNotifier((page) => repo.getOutlets(page: page));
});

class RespondentFormNotifier extends StateNotifier<RespondentFormData> {
  RespondentFormNotifier() : super(RespondentFormData());

  void update(RespondentFormData data) => state = data;

  void setOutletId(int id) {
    state = RespondentFormData(
      fullName: state.fullName,
      age: state.age,
      gender: state.gender,
      email: state.email,
      phone: state.phone,
      occupation: state.occupation,
      incomeRange: state.incomeRange,
      residenceArea: state.residenceArea,
      surveyDate: state.surveyDate,
      outletId: id,
    );
  }

  void reset({int defaultOutletId = 0}) {
    state = RespondentFormData(outletId: defaultOutletId);
  }
}

final respondentFormProvider =
    StateNotifierProvider<RespondentFormNotifier, RespondentFormData>((ref) {
  return RespondentFormNotifier();
});

class AnswerSelectionNotifier extends StateNotifier<Map<int, int>> {
  AnswerSelectionNotifier() : super({});

  void select(int questionId, int answerOptionId) {
    state = {...state, questionId: answerOptionId};
  }

  void clear() => state = {};
}

final answerSelectionProvider =
    StateNotifierProvider<AnswerSelectionNotifier, Map<int, int>>((ref) {
  return AnswerSelectionNotifier();
});
