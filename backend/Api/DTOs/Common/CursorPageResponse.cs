namespace Api.DTOs.Common;

/*
 * Standard cursor pagination wrapper for all list API responses.
 * Mobile passes NextCursor back as ?cursor= on the next request.
 */
public record CursorPageResponse<T>(
    IReadOnlyList<T> Items,
    string? NextCursor,
    bool HasMore,
    int Limit);
