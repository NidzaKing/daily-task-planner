using System.Net;
using System.Net.Http.Json;
using DailyTaskPlanner.Common.DTOs;
using DailyTaskPlanner.Tests.Infrastructure;

namespace DailyTaskPlanner.Tests;

/// <summary>The week and month views depend on this: a task is in range if the two intervals overlap.</summary>
public sealed class DateRangeTests : IDisposable
{
    private const string January = "get-all-date-range?startDate=2027-01-01T00:00:00&endDate=2027-01-31T23:59:59";

    private readonly ApiFactory _api = new();

    public void Dispose() => _api.Dispose();

    [Theory]
    [InlineData("2027-01-10T09:00:00", "2027-01-10T10:00:00", true)]  // inside
    [InlineData("2026-12-30T09:00:00", "2027-01-02T17:00:00", true)]  // starts before the range
    [InlineData("2027-01-30T09:00:00", "2027-02-02T17:00:00", true)]  // ends after the range
    [InlineData("2026-12-01T00:00:00", "2027-02-28T00:00:00", true)]  // covers the whole range
    [InlineData("2027-01-31T23:30:00", "2027-01-31T23:45:00", true)]  // late on the last day
    [InlineData("2026-12-31T09:00:00", "2026-12-31T23:59:59", false)] // ends just before
    [InlineData("2027-02-01T00:00:00", "2027-02-01T10:00:00", false)] // starts just after
    public async Task Returns_tasks_that_overlap_the_range(string start, string end, bool expected)
    {
        TestUser ana = await _api.CreateUserAsync("ana");
        await ana.CreateTaskAsync("Task", start, end);

        List<DailyTaskResponseDto> tasks = await ana.GetTasksAsync(January);

        Assert.Equal(expected, tasks.Count == 1);
    }

    [Fact]
    public async Task A_task_cannot_end_before_it_starts()
    {
        TestUser ana = await _api.CreateUserAsync("ana");

        HttpResponseMessage response = await ana.Client.PostAsJsonAsync(
            "/api/DailyTask/create", TestUser.TaskBody("Task", "2027-01-10T10:00:00", "2027-01-10T09:00:00"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
