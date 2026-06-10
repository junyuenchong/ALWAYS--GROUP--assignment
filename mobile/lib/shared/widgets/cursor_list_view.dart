import 'package:flutter/material.dart';
import '../../core/errors/error_messages.dart';
import '../../core/constants/pagination_constants.dart';
import '../providers/cursor_list_providers.dart';
import 'cursor_page_states.dart';

/*
 * Reusable infinite-scroll list for cursor-paginated data.
 * Pull down to refresh, scroll near bottom to load the next page.
 */
class CursorListView<T> extends StatefulWidget {
  const CursorListView({
    super.key,
    required this.state,
    required this.itemBuilder,
    required this.onLoadMore,
    this.onRefresh,
    this.onRetry,
    this.header,
    this.footer,
    this.emptyMessage = 'No items found.',
    this.padding = const EdgeInsets.all(16),
    this.itemSpacing = 0,
    this.cacheExtent = 600,
  });

  final CursorListState<T> state;
  final Widget Function(BuildContext context, T item) itemBuilder;
  final VoidCallback onLoadMore;
  final Future<void> Function()? onRefresh;
  final VoidCallback? onRetry;
  final Widget? header;
  final Widget? footer;
  final String emptyMessage;
  final EdgeInsets padding;
  final double itemSpacing;
  final double cacheExtent;

  @override
  State<CursorListView<T>> createState() => _CursorListViewState<T>();
}

class _CursorListViewState<T> extends State<CursorListView<T>> {
  final _controller = ScrollController();
  bool _loadMoreQueued = false;

  @override
  void initState() {
    super.initState();
    _controller.addListener(_onScroll);
  }

  @override
  void dispose() {
    _controller.dispose();
    super.dispose();
  }

  void _onScroll() {
    if (!_controller.hasClients || _loadMoreQueued) return;
    final position = _controller.position;
    if (position.pixels < position.maxScrollExtent - PaginationConstants.loadMoreThreshold) {
      return;
    }

    _loadMoreQueued = true;
    widget.onLoadMore();
    Future.delayed(const Duration(milliseconds: 350), () {
      if (mounted) _loadMoreQueued = false;
    });
  }

  Widget _buildList() {
    final state = widget.state;
    final itemCount = state.items.length + (state.hasMore || state.isLoadingMore ? 1 : 0);

    return ListView.separated(
      controller: _controller,
      padding: widget.padding,
      cacheExtent: widget.cacheExtent,
      addRepaintBoundaries: true,
      physics: const AlwaysScrollableScrollPhysics(),
      itemCount: itemCount,
      separatorBuilder: (_, __) => SizedBox(height: widget.itemSpacing),
      itemBuilder: (context, index) {
        if (index >= state.items.length) {
          return const Padding(
            padding: EdgeInsets.symmetric(vertical: 16),
            child: Center(child: CircularProgressIndicator(strokeWidth: 2)),
          );
        }

        return RepaintBoundary(
          child: widget.itemBuilder(context, state.items[index]),
        );
      },
    );
  }

  Widget _buildScrollableContent() {
    if (widget.header == null && widget.footer == null) {
      return _buildList();
    }

    return CustomScrollView(
      controller: _controller,
      cacheExtent: widget.cacheExtent,
      physics: const AlwaysScrollableScrollPhysics(),
      slivers: [
        if (widget.header != null) SliverToBoxAdapter(child: widget.header),
        SliverPadding(
          padding: widget.padding,
          sliver: SliverList.separated(
            itemCount: widget.state.items.length +
                (widget.state.hasMore || widget.state.isLoadingMore ? 1 : 0),
            separatorBuilder: (_, __) => SizedBox(height: widget.itemSpacing),
            itemBuilder: (context, index) {
              if (index >= widget.state.items.length) {
                return const Padding(
                  padding: EdgeInsets.symmetric(vertical: 16),
                  child: Center(child: CircularProgressIndicator(strokeWidth: 2)),
                );
              }
              return RepaintBoundary(
                child: widget.itemBuilder(context, widget.state.items[index]),
              );
            },
          ),
        ),
        if (widget.footer != null) SliverToBoxAdapter(child: widget.footer),
      ],
    );
  }

  @override
  Widget build(BuildContext context) {
    final state = widget.state;

    if (state.isLoading && state.items.isEmpty) {
      return const CursorListSkeleton();
    }

    if (state.error != null && state.items.isEmpty) {
      return CursorPageError(
        message: ErrorMessages.from(state.error),
        onRetry: widget.onRetry ??
            (widget.onRefresh != null
                ? () => widget.onRefresh!()
                : widget.onLoadMore),
      );
    }

    if (state.items.isEmpty) {
      return Center(child: Text(widget.emptyMessage));
    }

    final scrollable = _buildScrollableContent();

    if (widget.onRefresh == null) return scrollable;

    return RefreshIndicator(
      onRefresh: widget.onRefresh!,
      child: scrollable,
    );
  }
}
