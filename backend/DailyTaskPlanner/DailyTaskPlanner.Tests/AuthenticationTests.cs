using System.Net;
using System.Net.Http.Json;
using DailyTaskPlanner.Common.DTOs;
using DailyTaskPlanner.Tests.Infrastructure;

namespace DailyTaskPlanner.Tests;

public sealed class AuthenticationTests : IDisposable
{
    private readonly ApiFactory _api = new();

    public void Dispose() => _api.Dispose();

    [Theory]
    [InlineData("/api/DailyTask/get-all")]
    [InlineData("/api/DailyTask/get-all-shared")]
    [InlineData("/api/Users/get-all")]
    [InlineData("/api/Users/me")]
    [InlineData("/api/Ai/history")]
    public async Task Private_endpoints_reject_requests_without_a_token(string url)
    {
        HttpResponseMessage response = await _api.CreateClient().GetAsync(url);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Login_fails_with_a_wrong_password()
    {
        await _api.CreateUserAsync("ana");

        HttpResponseMessage response = await _api.CreateClient().PostAsJsonAsync(
            "/api/Auth/login", new { username = "ana", password = "wrong" });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task A_refresh_token_works_only_once()
    {
        TestUser ana = await _api.CreateUserAsync("ana");

        HttpResponseMessage first = await RefreshAsync(ana.Id, ana.Session.RefreshToken);
        HttpResponseMessage reused = await RefreshAsync(ana.Id, ana.Session.RefreshToken);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, reused.StatusCode);

        TokenResponseDto tokens = (await first.Content.ReadFromJsonAsync<TokenResponseDto>())!;
        HttpResponseMessage second = await RefreshAsync(ana.Id, tokens.RefreshToken);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
    }

    [Fact]
    public async Task A_refresh_token_does_not_work_for_another_user()
    {
        TestUser ana = await _api.CreateUserAsync("ana");
        TestUser marko = await _api.CreateUserAsync("marko");

        HttpResponseMessage response = await RefreshAsync(marko.Id, ana.Session.RefreshToken);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Logout_invalidates_the_refresh_token()
    {
        TestUser ana = await _api.CreateUserAsync("ana");

        HttpResponseMessage logout = await ana.Client.PostAsJsonAsync(
            "/api/Auth/logout", new { refreshToken = ana.Session.RefreshToken });
        HttpResponseMessage refresh = await RefreshAsync(ana.Id, ana.Session.RefreshToken);

        Assert.Equal(HttpStatusCode.OK, logout.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, refresh.StatusCode);
    }

    [Fact]
    public async Task Password_reset_does_not_reveal_whether_the_account_exists()
    {
        await _api.CreateUserAsync("ana");
        HttpClient client = _api.CreateClient();

        HttpResponseMessage known = await client.PostAsync("/api/Auth/reset-password?email=ana@example.test", null);
        HttpResponseMessage unknown = await client.PostAsync("/api/Auth/reset-password?email=nobody@example.test", null);

        Assert.Equal(known.StatusCode, unknown.StatusCode);
        Assert.Equal(await known.Content.ReadAsStringAsync(), await unknown.Content.ReadAsStringAsync());
        Assert.Equal(["ana@example.test"], _api.Emails.Recipients);
    }

    [Fact]
    public async Task Password_reset_ends_existing_sessions()
    {
        TestUser ana = await _api.CreateUserAsync("ana");

        await _api.CreateClient().PostAsync("/api/Auth/reset-password?email=ana@example.test", null);
        HttpResponseMessage refresh = await RefreshAsync(ana.Id, ana.Session.RefreshToken);

        Assert.Equal(HttpStatusCode.Unauthorized, refresh.StatusCode);
    }

    private Task<HttpResponseMessage> RefreshAsync(int userId, string refreshToken) =>
        _api.CreateClient().PostAsJsonAsync("/api/Auth/refresh-token", new { userId, refreshToken });
}
