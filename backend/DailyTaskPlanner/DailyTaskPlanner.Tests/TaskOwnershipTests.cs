using System.Net;
using System.Net.Http.Json;
using DailyTaskPlanner.Common.DTOs;
using DailyTaskPlanner.Tests.Infrastructure;

namespace DailyTaskPlanner.Tests;

/// <summary>A user must never see or change another user's tasks.</summary>
public sealed class TaskOwnershipTests : IDisposable
{
    private readonly ApiFactory _api = new();

    public void Dispose() => _api.Dispose();

    [Fact]
    public async Task Task_lists_contain_only_the_users_own_tasks()
    {
        TestUser ana = await _api.CreateUserAsync("ana");
        TestUser marko = await _api.CreateUserAsync("marko");
        await ana.CreateTaskAsync("Ana's task");
        await marko.CreateTaskAsync("Marko's task");

        string[] paths =
        [
            "get-all",
            "search?inputQuery=task",
            "get-all-date-range?startDate=2027-01-01T00:00:00&endDate=2027-01-31T23:59:59"
        ];

        foreach (string path in paths)
        {
            DailyTaskResponseDto task = Assert.Single(await marko.GetTasksAsync(path));
            Assert.Equal("Marko's task", task.Title);
        }
    }

    [Fact]
    public async Task Another_users_task_looks_like_it_does_not_exist_and_stays_unchanged()
    {
        TestUser ana = await _api.CreateUserAsync("ana");
        TestUser marko = await _api.CreateUserAsync("marko");
        DailyTaskResponseDto task = await ana.CreateTaskAsync("Private");
        string url = $"/api/DailyTask/{task.Id}";

        HttpResponseMessage[] responses =
        [
            await marko.Client.GetAsync(url),
            await marko.Client.PutAsJsonAsync(url, TestUser.TaskBody("Changed")),
            await marko.Client.PutAsync($"/api/DailyTask/deactivate/{task.Id}", null),
            await marko.Client.DeleteAsync(url)
        ];

        Assert.All(responses, response => Assert.Equal(HttpStatusCode.NotFound, response.StatusCode));

        DailyTaskResponseDto unchanged = Assert.Single(await ana.GetTasksAsync());
        Assert.Equal("Private", unchanged.Title);
        Assert.True(unchanged.IsActive);
    }

    [Fact]
    public async Task A_user_cannot_share_another_users_task()
    {
        TestUser ana = await _api.CreateUserAsync("ana");
        TestUser marko = await _api.CreateUserAsync("marko");
        DailyTaskResponseDto task = await ana.CreateTaskAsync("Private");

        HttpResponseMessage response = await marko.Client.PostAsJsonAsync(
            "/api/DailyTask/share", new { friendId = ana.Id, taskIds = new[] { task.Id } });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task A_user_cannot_update_another_users_profile()
    {
        TestUser ana = await _api.CreateUserAsync("ana");
        TestUser marko = await _api.CreateUserAsync("marko");

        HttpResponseMessage response = await marko.Client.PutAsJsonAsync(
            $"/api/Users/{ana.Id}", new { username = "hacked", email = "hacked@example.test" });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
