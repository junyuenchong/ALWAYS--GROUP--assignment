namespace Application.Common;

/*
 * Cursor pagination helpers — encode/decode cursors and build paged responses.
 * Used by survey list, questions, outlets, and report queries (Task 5).
 */
public static class CursorPagination
{
    public static int NormalizeLimit(int? limit) =>
        Math.Clamp(limit ?? CursorPaginationDefaults.DefaultLimit, 1, CursorPaginationDefaults.MaxLimit);

    // Base64 cursor token sent to mobile as ?cursor=
    public static string Encode(params string[] parts) =>
        Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(string.Join("|", parts)));

    public static IReadOnlyList<string>? TryDecode(string? cursor)
    {
        if (string.IsNullOrWhiteSpace(cursor)) return null;
        try
        {
            var text = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(cursor));
            return text.Split('|');
        }
        catch { return null; }
    }

    // Fetch limit+1 rows — extra row tells us HasMore without a COUNT query
    public static CursorPageResponse<T> BuildPage<T>(List<T> fetched, int limit, Func<T, string> encodeNextCursor)
    {
        var hasMore = fetched.Count > limit;
        var items = hasMore ? fetched.Take(limit).ToList() : fetched;
        string? nextCursor = hasMore && items.Count > 0 ? encodeNextCursor(items[^1]) : null;
        return new CursorPageResponse<T>(items, nextCursor, hasMore, limit);
    }

    // In-memory slice for pre-aggregated lists (merchandiser performance)
    public static CursorPageResponse<T> SliceOrdered<T>(
        IReadOnlyList<T> ordered, string? cursor, int limit, Func<T, string> encodeCursor)
    {
        IEnumerable<T> sequence = ordered;
        if (!string.IsNullOrWhiteSpace(cursor))
        {
            var passedCursor = false;
            sequence = ordered.Where(item =>
            {
                if (passedCursor) return true;
                if (encodeCursor(item) == cursor) { passedCursor = true; return false; }
                return false;
            });
        }
        return BuildPage(sequence.Take(limit + 1).ToList(), limit, encodeCursor);
    }
}

/*
 * Typed cursor keys per entity — keeps cursor format consistent and parseable.
 */
public static class CursorKeys
{
    public static string Survey(DateTime createdAt, int id) =>
        CursorPagination.Encode("survey", createdAt.ToString("O"), id.ToString());

    public static bool TryParseSurvey(string? cursor, out DateTime createdAt, out int id)
    {
        createdAt = default; id = default;
        var parts = CursorPagination.TryDecode(cursor);
        return parts is ["survey", var dateText, var idText]
            && DateTime.TryParse(dateText, out createdAt)
            && int.TryParse(idText, out id);
    }

    public static string Outlet(string name, int id) =>
        CursorPagination.Encode("outlet", name, id.ToString());

    public static bool TryParseOutlet(string? cursor, out string name, out int id)
    {
        name = string.Empty; id = default;
        var parts = CursorPagination.TryDecode(cursor);
        if (parts is not ["outlet", var nameText, var idText] || !int.TryParse(idText, out id))
            return false;
        name = nameText;
        return true;
    }

    public static string Question(int questionOrder, int id) =>
        CursorPagination.Encode("question", questionOrder.ToString(), id.ToString());

    public static bool TryParseQuestion(string? cursor, out int questionOrder, out int id)
    {
        questionOrder = default; id = default;
        var parts = CursorPagination.TryDecode(cursor);
        return parts is ["question", var orderText, var idText]
            && int.TryParse(orderText, out questionOrder)
            && int.TryParse(idText, out id);
    }

    public static string Performance(int surveysCompleted, int merchandiserId, int outletId) =>
        CursorPagination.Encode("perf", surveysCompleted.ToString(), merchandiserId.ToString(), outletId.ToString());

    public static bool TryParsePerformance(string? cursor, out int surveysCompleted, out int merchandiserId, out int outletId)
    {
        surveysCompleted = default; merchandiserId = default; outletId = default;
        var parts = CursorPagination.TryDecode(cursor);
        return parts is ["perf", var countText, var merchText, var outletText]
            && int.TryParse(countText, out surveysCompleted)
            && int.TryParse(merchText, out merchandiserId)
            && int.TryParse(outletText, out outletId);
    }
}
