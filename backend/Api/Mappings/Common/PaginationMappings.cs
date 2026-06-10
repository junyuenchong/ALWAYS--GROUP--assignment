using Application.Common;

namespace Api.Mappings.Common;

/*
 * Converts Application cursor page results into API JSON shape.
 * Reused by surveys, outlets, and report list endpoints.
 */
public static class PaginationMappings
{
    public static DTOs.Common.CursorPageResponse<TDto> ToDto<TApp, TDto>(
        this CursorPageResponse<TApp> page, Func<TApp, TDto> map) =>
        new(page.Items.Select(map).ToList(), page.NextCursor, page.HasMore, page.Limit);
}
