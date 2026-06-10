namespace Application.Common;

/* Incoming cursor page params from API query string */
public record CursorPageRequest(string? Cursor = null, int Limit = CursorPaginationDefaults.DefaultLimit);

/* Outgoing cursor page — shared shape for all list handlers */
public record CursorPageResponse<T>(
    IReadOnlyList<T> Items,
    string? NextCursor,
    bool HasMore,
    int Limit);

public static class CursorPaginationDefaults
{
    public const int DefaultLimit = 20;
    public const int MaxLimit = 100;
}
