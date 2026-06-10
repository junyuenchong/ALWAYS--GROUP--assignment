using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace Tests.Integration.Api;

/*
 * Integration tests for survey list and questions endpoints.
 */
[Trait("Category", "Integration")]
public class SurveyApiTests(CustomWebApplicationFactory factory) : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task GetActiveSurveys_ReturnsSeededSurvey()
    {
        var response = await _client.GetAsync("/api/surveys");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var page = await response.Content.ReadFromJsonAsync<CursorPage<ActiveSurveyApiItem>>();
        Assert.NotNull(page);
        Assert.Contains(page!.Items, s => s.Title == "Customer Product Preference Survey");
    }

    [Fact]
    public async Task GetSurveyQuestions_ReturnsQuestionsWithOptions()
    {
        var surveys = await _client.GetFromJsonAsync<CursorPage<ActiveSurveyApiItem>>("/api/surveys");
        var surveyId = surveys!.Items.First().Id;

        var response = await _client.GetAsync($"/api/surveys/{surveyId}/questions");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<SurveyQuestionsApiResponse>();
        Assert.NotNull(body);
        Assert.True(body!.TotalQuestions >= 3);
        Assert.Contains(body.Questions.Items, q => q.Options.Count >= 2);
    }

    // Minimal DTOs matching API JSON shape for deserialization in tests
    private sealed record CursorPage<T>(List<T> Items, string? NextCursor, bool HasMore, int Limit);

    private sealed record ActiveSurveyApiItem(int Id, string Title, string? Description, int QuestionCount);

    private sealed record SurveyQuestionsApiResponse(
        int SurveyId,
        string Title,
        int TotalQuestions,
        int TotalRequiredQuestions,
        CursorPage<QuestionApiItem> Questions);

    private sealed record QuestionApiItem(
        int Id,
        string QuestionText,
        int QuestionOrder,
        bool IsRequired,
        List<OptionApiItem> Options);

    private sealed record OptionApiItem(int Id, string OptionKey, string OptionText, int OptionOrder);
}
