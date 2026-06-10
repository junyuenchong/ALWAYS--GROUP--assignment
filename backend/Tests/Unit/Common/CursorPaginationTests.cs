using Application.Common;
using Xunit;

namespace Tests.Unit.Common;

/*
 * Unit tests for cursor limit clamping and BuildPage HasMore logic.
 */
[Trait("Category", "Unit")]
public class CursorPaginationTests
{
    [Theory]
    [InlineData(null, 20)]
    [InlineData(0, 1)]
    [InlineData(500, 100)]
    public void NormalizeLimit_ClampsToAllowedRange(int? input, int expected)
    {
        Assert.Equal(expected, CursorPagination.NormalizeLimit(input));
    }

    [Fact]
    public void BuildPage_ReturnsNextCursor_WhenMoreItemsExist()
    {
        var items = Enumerable.Range(1, 4).Select(i => $"item-{i}").ToList();

        var page = CursorPagination.BuildPage(items, 3, x => x);

        Assert.Equal(3, page.Items.Count);
        Assert.True(page.HasMore);
        Assert.Equal("item-3", page.NextCursor);
    }
}
