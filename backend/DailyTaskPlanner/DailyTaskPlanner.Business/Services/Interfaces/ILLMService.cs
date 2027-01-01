using DailyTaskPlanner.Common;
using DailyTaskPlanner.Common.DTOs;

namespace DailyTaskPlanner.Business.Services.Interfaces;

public interface ILLMService
{
    Task<ResultPackage<string>> ProcessQueryAsync(
        int userId, string query, DateOnly? endDate, CancellationToken cancellationToken = default);

    Task<List<ChatMessageDto>> GetChatHistoryAsync(int userId, CancellationToken cancellationToken = default);

    Task ClearChatHistoryAsync(int userId, CancellationToken cancellationToken = default);
}