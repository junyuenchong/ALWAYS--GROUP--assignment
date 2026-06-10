import 'package:flutter_riverpod/flutter_riverpod.dart';
import '../../../../shared/models/pagination_models.dart';
import '../../../../shared/providers/cursor_list_providers.dart';
import '../../data/models/report_models.dart';
import '../../data/report_repository.dart';

class ReportSummaryState {
  final String surveyTitle;
  final int totalResponses;
  final CursorListState<QuestionSummary> questions;
  final bool hasLoaded;

  const ReportSummaryState({
    this.surveyTitle = '',
    this.totalResponses = 0,
    this.questions = const CursorListState(),
    this.hasLoaded = false,
  });

  ReportSummaryState copyWith({
    String? surveyTitle,
    int? totalResponses,
    CursorListState<QuestionSummary>? questions,
    bool? hasLoaded,
  }) =>
      ReportSummaryState(
        surveyTitle: surveyTitle ?? this.surveyTitle,
        totalResponses: totalResponses ?? this.totalResponses,
        questions: questions ?? this.questions,
        hasLoaded: hasLoaded ?? this.hasLoaded,
      );
}

/*
 * Lazy cursor loader for one survey report.
 * Only fetches when the user expands a report card.
 */
class ReportSummaryNotifier extends StateNotifier<ReportSummaryState> {
  ReportSummaryNotifier(this._repo, this.surveyId) : super(const ReportSummaryState());

  final ReportRepository _repo;
  final int surveyId;

  Future<void> loadInitial() async {
    if (state.hasLoaded || state.questions.isLoading) return;

    state = state.copyWith(
      questions: state.questions.copyWith(isLoading: true, clearError: true),
    );

    try {
      final report = await _repo.getSurveySummary(surveyId);
      state = ReportSummaryState(
        surveyTitle: report.surveyTitle,
        totalResponses: report.totalResponses,
        questions: CursorListState(
          items: report.questions.items,
          nextCursor: report.questions.nextCursor,
          hasMore: report.questions.hasMore,
        ),
        hasLoaded: true,
      );
    } catch (e) {
      state = state.copyWith(
        questions: state.questions.copyWith(isLoading: false, error: e),
      );
    }
  }

  Future<void> loadMore() async {
    final q = state.questions;
    if (!q.hasMore || q.isLoadingMore || q.nextCursor == null) return;

    state = state.copyWith(
      questions: q.copyWith(isLoadingMore: true, clearError: true),
    );

    try {
      final report = await _repo.getSurveySummary(
        surveyId,
        page: CursorPageRequest(cursor: q.nextCursor),
      );
      state = state.copyWith(
        questions: CursorListState(
          items: [...q.items, ...report.questions.items],
          nextCursor: report.questions.nextCursor,
          hasMore: report.questions.hasMore,
        ),
      );
    } catch (e) {
      state = state.copyWith(
        questions: q.copyWith(isLoadingMore: false, error: e),
      );
    }
  }
}

final reportSummaryProvider = StateNotifierProvider.autoDispose
    .family<ReportSummaryNotifier, ReportSummaryState, int>((ref, surveyId) {
  return ReportSummaryNotifier(ref.watch(reportRepositoryProvider), surveyId);
});
