using DailyTaskPlanner.Common.DTOs;
using DailyTaskPlanner.Data.Models;

namespace DailyTaskPlanner.Business.Mappings;

public static class TaskMappings
{
    public static DailyTaskResponseDto ToResponseDto(this DailyTask task) => new()
    {
        Id = task.Id,
        Title = task.Title,
        Description = task.Description,
        StartDate = task.StartDate,
        EndDate = task.EndDate,
        IsUrgent = task.IsUrgent,
        IsActive = task.IsActive,
        UserId = task.UserId
    };

    public static List<DailyTaskResponseDto> ToResponseDtos(this IEnumerable<DailyTask> tasks) =>
        tasks.Select(t => t.ToResponseDto()).ToList();
}