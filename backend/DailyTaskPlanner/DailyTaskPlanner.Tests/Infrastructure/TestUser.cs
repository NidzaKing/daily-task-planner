using System.Net.Http.Json;
using DailyTaskPlanner.Common.DTOs;

namespace DailyTaskPlanner.Tests.Infrastructure;

public sealed record TestUser(HttpClient Client, LoginResponseDto Session)
{
    public int Id => Session.UserId;

    public async Task<DailyTaskResponseDto> CreateTaskAsync(
        string title,
        string start = "2027-01-10T09:00:00",
        string end = "2027-01-10T10:00:00",
        string? description = null)
    {
        HttpResponseMessage response = await Client.PostAsJsonAsync(
            "/api/DailyTask/create", TaskBody(title, start, end, description));
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<DailyTaskResponseDto>())!;
    }

    public async Task<List<DailyTaskResponseDto>> GetTasksAsync(string path = "get-all") =>
        (await Client.GetFromJsonAsync<List<DailyTaskResponseDto>>($"/api/DailyTask/{path}"))!;

    public static object TaskBody(
        string title,
        string start = "2027-01-10T09:00:00",
        string end = "2027-01-10T10:00:00",
        string? description = null) =>
        new { title, description, startDate = start, endDate = end, isUrgent = false };
}
