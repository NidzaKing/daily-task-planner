using DailyTaskPlanner.Common;
using DailyTaskPlanner.Common.DTOs;
using DailyTaskPlanner.Common.Enums;

namespace DailyTaskPlanner.Business.Services.Interfaces;

public interface IDailyTaskService
{
    Task<DailyTaskResponseDto?> GetTaskByIdAsync(int userId, int taskId);
    Task<List<DailyTaskResponseDto>> GetAllTasksByUserIdAsync(int userId);
    Task<List<DailyTaskResponseDto>> GetTasksByDateRangeAsync(int userId, DateTime startDate, DateTime endDate);
    Task<List<DailyTaskResponseDto>> SearchTasksAsync(int userId, string? inputQuery, DateTime? startDate, DateTime? endDate);

    Task<ResultPackage<DailyTaskResponseDto>> CreateTaskAsync(int userId, DailyTaskDto task);
    Task<ResultPackage<bool>> UpdateTaskAsync(int userId, int taskId, DailyTaskDto task);
    Task<ResultPackage<bool>> DeleteTaskAsync(int userId, int taskId);
    Task<ResultPackage<bool>> LogicalDeleteTaskAsync(int userId, int taskId);

    Task<ShareTaskResult> ShareTasksAsync(int userId, int friendId, List<int> taskIds);
    Task<List<GetSharedTaskDto>> GetSharedTasksAsync(int userId);
}