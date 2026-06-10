/*
 * Shared cursor pagination models.
 * Same shape as backend CursorPageDto<T> — used by surveys, outlets, and reports.
 */
class CursorPage<T> {
  final List<T> items;
  final String? nextCursor;
  final bool hasMore;
  final int limit;

  CursorPage({
    required this.items,
    this.nextCursor,
    required this.hasMore,
    required this.limit,
  });

  factory CursorPage.fromJson(
    Map<String, dynamic> json,
    T Function(Map<String, dynamic>) fromJsonT,
  ) =>
      CursorPage(
        items: (json['items'] as List<dynamic>)
            .map((e) => fromJsonT(e as Map<String, dynamic>))
            .toList(),
        nextCursor: json['nextCursor'] as String?,
        hasMore: json['hasMore'] as bool,
        limit: json['limit'] as int,
      );

  // Merge the next page when user scrolls to the bottom
  CursorPage<T> append(CursorPage<T> next) => CursorPage(
        items: [...items, ...next.items],
        nextCursor: next.nextCursor,
        hasMore: next.hasMore,
        limit: next.limit,
      );
}

/*
 * Query params sent to list endpoints: ?cursor=...&limit=20
 * Leave cursor null on the first request.
 */
class CursorPageRequest {
  final String? cursor;
  final int limit;

  const CursorPageRequest({this.cursor, this.limit = 15});

  Map<String, dynamic> toQueryParams() => {
        if (cursor != null) 'cursor': cursor,
        'limit': limit,
      };
}
