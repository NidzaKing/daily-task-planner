using DailyTaskPlanner.Business.Services.Interfaces;
using DailyTaskPlanner.Common;
using DailyTaskPlanner.Common.DTOs;
using DailyTaskPlanner.Common.Enums;
using Microsoft.AspNetCore.Mvc;

namespace DailyTaskPlanner.Api.Controllers;

public class DailyTaskController(IDailyTaskService dailyTaskService) : ApiControllerBase
{
    [HttpGet("get-all")]
    public async Task<IActionResult> GetAllTasks()
    {
        List<DailyTaskResponseDto> tasks = await dailyTaskService.GetAllTasksByUserIdAsync(CurrentUserId);
        return Ok(tasks);
    }

    [HttpGet("get-all-date-range")]
    public async Task<IActionResult> GetTasksByDateRange(
        [FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
    {
        if (endDate < startDate)
        {
            return Fail(ResultStatus.BadRequest, "End date cannot be before start date.");
        }

        List<DailyTaskResponseDto> tasks =
            await dailyTaskService.GetTasksByDateRangeAsync(CurrentUserId, startDate, endDate);
        return Ok(tasks);
    }

    [HttpGet("search")]
    public async Task<IActionResult> SearchTasks(
        [FromQuery] string? inputQuery, [FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
    {
        List<DailyTaskResponseDto> tasks =
            await dailyTaskService.SearchTasksAsync(CurrentUserId, inputQuery, startDate, endDate);
        return Ok(tasks);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetTaskById(int id)
    {
        DailyTaskResponseDto? task = await dailyTaskService.GetTaskByIdAsync(CurrentUserId, id);

        if (task is null)
        {
            return Fail(ResultStatus.NotFound, $"Task with Id {id} not found");
        }

        return Ok(task);
    }

    [HttpPost("create")]
    public async Task<IActionResult> CreateTask([FromBody] DailyTaskDto task)
    {
        ResultPackage<DailyTaskResponseDto> result =
            await dailyTaskService.CreateTaskAsync(CurrentUserId, task);

        if (!Succeeded(result.Status))
        {
            return Fail(result.Status, result.Message);
        }

        return CreatedAtAction(nameof(GetTaskById), new { id = result.Data!.Id }, result.Data);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateTask(int id, [FromBody] DailyTaskDto task)
    {
        ResultPackage<bool> result = await dailyTaskService.UpdateTaskAsync(CurrentUserId, id, task);

        if (!Succeeded(result.Status))
        {
            return Fail(result.Status, result.Message);
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteTask(int id)
    {
        ResultPackage<bool> result = await dailyTaskService.DeleteTaskAsync(CurrentUserId, id);

        if (!Succeeded(result.Status))
        {
            return Fail(result.Status, result.Message);
        }

        return NoContent();
    }

    [HttpPut("deactivate/{id:int}")]
    public async Task<IActionResult> DeactivateTask(int id)
    {
        ResultPackage<bool> result = await dailyTaskService.LogicalDeleteTaskAsync(CurrentUserId, id);

        if (!Succeeded(result.Status))
        {
            return Fail(result.Status, result.Message);
        }

        return NoContent();
    }

    [HttpPost("share")]
    public async Task<IActionResult> ShareTasks([FromBody] ShareTasksDto request)
    {
        ShareTaskResult result =
            await dailyTaskService.ShareTasksAsync(CurrentUserId, request.FriendId, request.TaskIds);

        return result switch
        {
            ShareTaskResult.Success => Ok(new { message = "Tasks shared successfully." }),
            ShareTaskResult.TaskNotFound => Fail(ResultStatus.NotFound, "One or more tasks were not found."),
            ShareTaskResult.FriendNotFound => Fail(ResultStatus.NotFound, "Friend not found."),
            ShareTaskResult.AlreadyShared => Fail(ResultStatus.Conflict, "One or more tasks are already shared with this user."),
            ShareTaskResult.CannotShareWithSelf => Fail(ResultStatus.BadRequest, "You cannot share tasks with yourself."),
            _ => Fail(ResultStatus.InternalServerError, "An unexpected error occurred.")
        };
    }

    [HttpGet("get-all-shared")]
    public async Task<IActionResult> GetAllSharedTasks()
    {
        List<GetSharedTaskDto> sharedTasks = await dailyTaskService.GetSharedTasksAsync(CurrentUserId);
        return Ok(sharedTasks);
    }
}