using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace Tests.Integration.Api;

/*
 * Integration tests for POST /api/auth/login.
 */
[Trait("Category", "Integration")]
public class AuthApiTests(CustomWebApplicationFactory factory) : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Login_ReturnsOk_WithValidCredentials()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login",
            new { username = "alice", password = "password123" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<LoginApiResponse>();
        Assert.NotNull(body);
        Assert.Equal("Alice Tan", body.FullName);
        Assert.False(string.IsNullOrWhiteSpace(body.Token));
    }

    [Fact]
    public async Task Login_ReturnsUnauthorized_WithInvalidPassword()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login",
            new { username = "alice", password = "wrong" });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private sealed record LoginApiResponse(
        int MerchandiserId,
        string FullName,
        int AssignedOutletId,
        string AssignedOutletName,
        string Token);
}
