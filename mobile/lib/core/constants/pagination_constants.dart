/*
 * Shared pagination defaults for cursor-based API calls.
 * Smaller first page = faster initial render on mobile.
 */
class PaginationConstants {
  static const int defaultLimit = 15;
  static const double loadMoreThreshold = 280;
}
