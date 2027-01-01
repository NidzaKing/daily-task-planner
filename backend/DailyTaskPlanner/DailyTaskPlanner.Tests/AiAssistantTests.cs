using System.Net;
using System.Net.Http.Json;
using DailyTaskPlanner.Common.DTOs;
using DailyTaskPlanner.Tests.Infrastructure;

namespace DailyTaskPlanner.Tests;

/// <summary>These tests check what we send to the model, not how well the model answers.</summary>
public sealed class AiAssistantTests : IDisposable
{
    private readonly ApiFactory _api = new();

    public void Dispose() => _api.Dispose();

    [Fact]
    public async Task The_model_receives_only_the_users_own_active_tasks()
    {
        TestUser ana = await _api.CreateUserAsync("ana");
        TestUser marko = await _api.CreateUserAsync("marko");
        await ana.CreateTaskAsync("Secret plan");
        await marko.CreateTaskAsync("Football practice");
        DailyTaskResponseDto deleted = await marko.CreateTaskAsync("Deleted task");
        await marko.Client.PutAsync($"/api/DailyTask/deactivate/{deleted.Id}", null);

        string prompt = await AskAsync(marko);

        Assert.Contains("Football practice", prompt);
        Assert.DoesNotContain("Secret plan", prompt);
        Assert.DoesNotContain("Deleted task", prompt);
    }

    [Fact]
    public async Task Each_task_is_one_line_and_the_prompt_has_no_windows_line_endings()
    {
        TestUser ana = await _api.CreateUserAsync("ana");
        await ana.CreateTaskAsync("Report", "2027-01-10T09:00:00", "2027-01-12T10:00:00", "First line\r\nsecond line");

        string prompt = await AskAsync(ana);

        Assert.Contains(
            "• Report (Starts: 10/01/2027, Due: 12/01/2027) - Not urgent - Details: First line second line\n", prompt);
        Assert.DoesNotContain("\r", prompt);
    }

    private async Task<string> AskAsync(TestUser user)
    {
        HttpResponseMessage response = await user.Client.PostAsJsonAsync(
            "/api/Ai/query-llm", new { query = "What tasks do I have?" });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        return string.Join('\n', _api.Chat.LastMessages.Select(message => message.Text));
    }
}
