using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Json;
using DailyTaskPlanner.Business.Prompts;
using DailyTaskPlanner.Business.Services.Interfaces;
using DailyTaskPlanner.Common;
using DailyTaskPlanner.Common.DTOs;
using DailyTaskPlanner.Common.Enums;
using DailyTaskPlanner.Data;
using DailyTaskPlanner.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;

namespace DailyTaskPlanner.Business.Services;

public class LLMService(
    AppDbContext context,
    IDailyTaskService dailyTaskService,
    IChatClient chatClient,
    ILogger<LLMService> logger) : ILLMService
{
    private const string UserRole = "user";
    private const string AssistantRole = "assistant";
    private const int MaxHistoryMessages = 10;
    private const string DateFormat = "dd/MM/yyyy";

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public async Task<ResultPackage<string>> ProcessQueryAsync(
        int userId, string query, DateOnly? endDate, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return new(ResultStatus.BadRequest, "Please provide a valid query");
        }

        string trimmedQuery = query.Trim();

        if (trimmedQuery.Equals("hi", StringComparison.OrdinalIgnoreCase) ||
            trimmedQuery.Equals("hello", StringComparison.OrdinalIgnoreCase))
        {
            return new("Hello, I'm your personal tasks assistant. How can I help?");
        }

        List<DailyTaskResponseDto> allTasks = await dailyTaskService.GetAllTasksByUserIdAsync(userId);

        List<DailyTaskResponseDto> tasks = allTasks
            .Where(t => t.IsActive &&
                        (endDate is null || DateOnly.FromDateTime(t.EndDate) <= endDate))
            .OrderBy(t => t.EndDate)
            .ToList();

        if (tasks.Count == 0)
        {
            return new("You currently have no tasks");
        }

        List<AIChatHistory> history = await context.AIChatHistory
            .AsNoTracking()
            .Where(h => h.UserId == userId && !h.IsDeleted)
            .OrderByDescending(h => h.Timestamp)
            .ThenByDescending(h => h.Id)
            .Take(MaxHistoryMessages)
            .ToListAsync(cancellationToken);
        history.Reverse();

        // ---------- Sastavljanje poruka za model ----------
        string today = DateOnly.FromDateTime(DateTime.Now).ToString(DateFormat, CultureInfo.InvariantCulture);
        string tasksJson = BuildTasksJson(tasks);

        var messages = new List<ChatMessage>
        {
            new(ChatRole.System, LlmPrompts.BuildSystemPrompt(today))
        };

        messages.AddRange(history.Select(h =>
            new ChatMessage(h.Role == UserRole ? ChatRole.User : ChatRole.Assistant, h.Content)));

        // Aktuelan spisak zadataka ide uz samo pitanje, u poslednjoj poruci.
        messages.Add(new ChatMessage(ChatRole.User, LlmPrompts.BuildUserMessage(tasksJson, trimmedQuery)));
        // --------------------------------------------------

        string answer;
        try
        {
            ChatResponse response = await chatClient.GetResponseAsync(
                messages, cancellationToken: cancellationToken);
            answer = response.Text;
        }
        catch (Exception ex) when (
            (ex is HttpRequestException or TaskCanceledException) &&
            !cancellationToken.IsCancellationRequested)
        {
            logger.LogError(ex, "Ollama request failed for user {UserId}", userId);
            return new(ResultStatus.ServiceUnavailable,
                "The AI assistant is currently unavailable. Please try again later.");
        }

        if (string.IsNullOrWhiteSpace(answer))
        {
            return new(ResultStatus.ServiceUnavailable, "The AI assistant returned an empty answer.");
        }

        // U istoriji čuvamo samo pitanje, bez spiska zadataka.
        context.AIChatHistory.AddRange(
            new AIChatHistory { Role = UserRole, Content = trimmedQuery, UserId = userId },
            new AIChatHistory { Role = AssistantRole, Content = answer, UserId = userId });

        await context.SaveChangesAsync(cancellationToken);

        return new(answer);
    }

    public async Task<List<ChatMessageDto>> GetChatHistoryAsync(
        int userId, CancellationToken cancellationToken = default)
    {
        List<AIChatHistory> history = await context.AIChatHistory
            .AsNoTracking()
            .Where(h => h.UserId == userId && !h.IsDeleted)
            .OrderByDescending(h => h.Timestamp)
            .ThenByDescending(h => h.Id)
            .Take(MaxHistoryMessages)
            .ToListAsync(cancellationToken);

        history.Reverse();

        return history
            .Select(h => new ChatMessageDto { Role = h.Role, Content = h.Content })
            .ToList();
    }

    public async Task ClearChatHistoryAsync(int userId, CancellationToken cancellationToken = default)
    {
        await context.AIChatHistory
            .Where(h => h.UserId == userId && !h.IsDeleted)
            .ExecuteUpdateAsync(s => s.SetProperty(h => h.IsDeleted, true), cancellationToken);
    }

    private static string BuildTasksJson(IEnumerable<DailyTaskResponseDto> tasks) =>
        JsonSerializer.Serialize(tasks.Select(t => new
        {
            t.Title,
            t.Description,
            StartDate = t.StartDate.ToString(DateFormat, CultureInfo.InvariantCulture),
            DueDate = t.EndDate.ToString(DateFormat, CultureInfo.InvariantCulture),
            t.IsUrgent
        }), JsonOptions);
}