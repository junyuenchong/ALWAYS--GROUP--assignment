import 'package:flutter_riverpod/flutter_riverpod.dart';
import '../models/pagination_models.dart';

class CursorListState<T> {
  final List<T> items;
  final String? nextCursor;
  final bool hasMore;
  final bool isLoading;
  final bool isLoadingMore;
  final bool isRefreshing;
  final Object? error;

  const CursorListState({
    this.items = const [],
    this.nextCursor,
    this.hasMore = false,
    this.isLoading = false,
    this.isLoadingMore = false,
    this.isRefreshing = false,
    this.error,
  });

  CursorListState<T> copyWith({
    List<T>? items,
    String? nextCursor,
    bool? hasMore,
    bool? isLoading,
    bool? isLoadingMore,
    bool? isRefreshing,
    Object? error,
    bool clearError = false,
  }) =>
      CursorListState(
        items: items ?? this.items,
        nextCursor: nextCursor ?? this.nextCursor,
        hasMore: hasMore ?? this.hasMore,
        isLoading: isLoading ?? this.isLoading,
        isLoadingMore: isLoadingMore ?? this.isLoadingMore,
        isRefreshing: isRefreshing ?? this.isRefreshing,
        error: clearError ? null : (error ?? this.error),
      );
}

/*
 * Generic cursor list notifier — one implementation for surveys, outlets, reports.
 * Guards duplicate requests and supports pull-to-refresh.
 */
class CursorListNotifier<T> extends StateNotifier<CursorListState<T>> {
  CursorListNotifier(
    this._fetchPage, {
    bool autoLoad = true,
  }) : super(CursorListState(isLoading: autoLoad)) {
    if (autoLoad) loadInitial();
  }

  final Future<CursorPage<T>> Function(CursorPageRequest page) _fetchPage;

  Future<void> loadInitial() async {
    if (state.isLoading && state.items.isNotEmpty) return;

    state = state.copyWith(isLoading: true, clearError: true);
    try {
      final page = await _fetchPage(const CursorPageRequest());
      state = CursorListState(
        items: page.items,
        nextCursor: page.nextCursor,
        hasMore: page.hasMore,
      );
    } catch (e) {
      state = state.copyWith(isLoading: false, error: e);
    }
  }

  Future<void> refresh() async {
    state = state.copyWith(isRefreshing: true, clearError: true);
    try {
      final page = await _fetchPage(const CursorPageRequest());
      state = CursorListState(
        items: page.items,
        nextCursor: page.nextCursor,
        hasMore: page.hasMore,
      );
    } catch (e) {
      state = state.copyWith(isRefreshing: false, error: e);
    }
  }

  Future<void> loadMore() async {
    if (!state.hasMore || state.isLoadingMore || state.nextCursor == null) return;

    state = state.copyWith(isLoadingMore: true, clearError: true);
    try {
      final page = await _fetchPage(CursorPageRequest(cursor: state.nextCursor));
      state = CursorListState(
        items: [...state.items, ...page.items],
        nextCursor: page.nextCursor,
        hasMore: page.hasMore,
        isLoadingMore: false,
      );
    } catch (e) {
      state = state.copyWith(isLoadingMore: false, error: e);
    }
  }
}
