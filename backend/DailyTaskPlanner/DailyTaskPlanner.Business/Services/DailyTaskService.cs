using DailyTaskPlanner.Business.Mappings;
using DailyTaskPlanner.Business.Services.Interfaces;
using DailyTaskPlanner.Common;
using DailyTaskPlanner.Common.DTOs;
using DailyTaskPlanner.Common.Enums;
using DailyTaskPlanner.Data;
using DailyTaskPlanner.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DailyTaskPlanner.Business.Services;

public class DailyTaskService(AppDbContext context, ILogger<DailyTaskService> logger) : IDailyTaskService
{
    public async Task<DailyTaskResponseDto?> GetTaskByIdAsync(int userId, int taskId)
    {
        DailyTask? task = await context.DailyTasks
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == taskId && t.UserId == userId);

        return task?.ToResponseDto();
    }

    public async Task<List<DailyTaskResponseDto>> GetAllTasksByUserIdAsync(int userId)
    {
        List<DailyTask> tasks = await context.DailyTasks
            .AsNoTracking()
            .Where(t => t.UserId == userId)
            .OrderBy(t => t.StartDate)
            .ToListAsync();

        return tasks.ToResponseDtos();
    }

    public async Task<List<DailyTaskResponseDto>> GetTasksByDateRangeAsync(
        int userId, DateTime startDate, DateTime endDate)
    {
        // Zadatak je u opsegu ako se njegov interval preklapa sa traženim.
        List<DailyTask> tasks = await context.DailyTasks
            .AsNoTracking()
            .Where(t => t.UserId == userId &&
                        t.StartDate <= endDate &&
                        t.EndDate >= startDate)
            .OrderBy(t => t.StartDate)
            .ToListAsync();

        return tasks.ToResponseDtos();
    }

    public async Task<List<DailyTaskResponseDto>> SearchTasksAsync(
        int userId, string? inputQuery, DateTime? startDate, DateTime? endDate)
    {
        IQueryable<DailyTask> query = context.DailyTasks
            .AsNoTracking()
            .Where(t => t.UserId == userId);

        string? searchTerm = inputQuery?.Trim();
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(t =>
                t.Title.Contains(searchTerm) ||
                (t.Description != null && t.Description.Contains(searchTerm)));
        }

        if (startDate.HasValue)
        {
            query = query.Where(t => t.StartDate >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            query = query.Where(t => t.EndDate <= endDate.Value);
        }

        List<DailyTask> tasks = await query.OrderBy(t => t.StartDate).ToListAsync();
        return tasks.ToResponseDtos();
    }

    public async Task<ResultPackage<DailyTaskResponseDto>> CreateTaskAsync(int userId, DailyTaskDto dto)
    {
        if (dto.EndDate < dto.StartDate)
        {
            return new(ResultStatus.BadRequest, "End date cannot be before start date");
        }

        var task = new DailyTask
        {
            Title = dto.Title,
            Description = dto.Description,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            IsUrgent = dto.IsUrgent,
            UserId = userId
        };

        context.DailyTasks.Add(task);

        try
        {
            await context.SaveChangesAsync();
            return new(task.ToResponseDto(), ResultStatus.Created, "Task created successfully");
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Failed to create task for user {UserId}", userId);
            return new(ResultStatus.InternalServerError, "Error saving to database");
        }
    }

    public async Task<ResultPackage<bool>> UpdateTaskAsync(int userId, int taskId, DailyTaskDto dto)
    {
        if (dto.EndDate < dto.StartDate)
        {
            return new(false, ResultStatus.BadRequest, "End date cannot be before start date");
        }

        DailyTask? task = await context.DailyTasks
            .FirstOrDefaultAsync(t => t.Id == taskId && t.UserId == userId);

        if (task is null)
        {
            return new(false, ResultStatus.NotFound, $"Task with Id {taskId} not found");
        }

        task.Title = dto.Title;
        task.Description = dto.Description;
        task.StartDate = dto.StartDate;
        task.EndDate = dto.EndDate;
        task.IsUrgent = dto.IsUrgent;

        try
        {
            await context.SaveChangesAsync();
            return new(true, ResultStatus.OK, $"Task with Id {taskId} successfully updated");
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Failed to update task {TaskId}", taskId);
            return new(false, ResultStatus.InternalServerError, "Error saving to database");
        }
    }

    public async Task<ResultPackage<bool>> DeleteTaskAsync(int userId, int taskId)
    {
        DailyTask? task = await context.DailyTasks
            .FirstOrDefaultAsync(t => t.Id == taskId && t.UserId == userId);

        if (task is null)
        {
            return new(false, ResultStatus.NotFound, $"Task with Id {taskId} not found");
        }

        context.DailyTasks.Remove(task);

        try
        {
            await context.SaveChangesAsync();
            return new(true, ResultStatus.OK, $"Task with Id {taskId} successfully deleted");
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Failed to delete task {TaskId}", taskId);
            return new(false, ResultStatus.InternalServerError, "Error saving to database");
        }
    }

    public async Task<ResultPackage<bool>> LogicalDeleteTaskAsync(int userId, int taskId)
    {
        DailyTask? task = await context.DailyTasks
            .FirstOrDefaultAsync(t => t.Id == taskId && t.UserId == userId);

        if (task is null)
        {
            return new(false, ResultStatus.NotFound, $"Task with Id {taskId} not found");
        }

        task.IsActive = false;

        try
        {
            await context.SaveChangesAsync();
            return new(true, ResultStatus.OK, $"Task with Id {taskId} successfully deactivated");
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Failed to deactivate task {TaskId}", taskId);
            return new(false, ResultStatus.InternalServerError, "Error saving to database");
        }
    }

    public async Task<ShareTaskResult> ShareTasksAsync(int userId, int friendId, List<int> taskIds)
    {
        if (userId == friendId)
        {
            return ShareTaskResult.CannotShareWithSelf;
        }

        if (!await context.Users.AnyAsync(u => u.Id == friendId))
        {
            return ShareTaskResult.FriendNotFound;
        }

        List<int> distinctIds = taskIds.Distinct().ToList();

        // Svi zadaci moraju postojati i pripadati korisniku koji ih deli.
        int ownedCount = await context.DailyTasks
            .CountAsync(t => distinctIds.Contains(t.Id) && t.UserId == userId);

        if (distinctIds.Count == 0 || ownedCount != distinctIds.Count)
        {
            return ShareTaskResult.TaskNotFound;
        }

        bool alreadyShared = await context.SharedTasks
            .AnyAsync(st => distinctIds.Contains(st.DailyTaskId) && st.FriendId == friendId);

        if (alreadyShared)
        {
            return ShareTaskResult.AlreadyShared;
        }

        context.SharedTasks.AddRange(distinctIds.Select(id => new SharedTask
        {
            DailyTaskId = id,
            UserId = userId,
            FriendId = friendId
        }));

        try
        {
            await context.SaveChangesAsync();
            return ShareTaskResult.Success;
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Failed to share tasks from user {UserId} to {FriendId}", userId, friendId);
            return ShareTaskResult.DatabaseError;
        }
    }

    public async Task<List<GetSharedTaskDto>> GetSharedTasksAsync(int userId)
    {
        return await context.SharedTasks
            .AsNoTracking()
            .Where(st => (st.UserId == userId || st.FriendId == userId) && st.DailyTask.IsActive)
            .Select(st => new GetSharedTaskDto
            {
                Id = st.DailyTaskId,
                UserId = st.UserId,
                FriendId = st.FriendId,
                Title = st.DailyTask.Title,
                Description = st.DailyTask.Description,
                StartDate = st.DailyTask.StartDate,
                EndDate = st.DailyTask.EndDate,
                IsUrgent = st.DailyTask.IsUrgent
            })
            .ToListAsync();
    }
}