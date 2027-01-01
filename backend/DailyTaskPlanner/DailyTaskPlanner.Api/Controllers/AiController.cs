using DailyTaskPlanner.Business.Services.Interfaces;
using DailyTaskPlanner.Common;
using DailyTaskPlanner.Common.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace DailyTaskPlanner.Api.Controllers;

public class AiController(ILLMService llmService) : ApiControllerBase
{
    [HttpPost("query-llm")]
    public async Task<IActionResult> QueryLlm(
        [FromBody] QueryLLMRequestDto request, CancellationToken cancellationToken)
    {
        ResultPackage<string> result = await llmService.ProcessQueryAsync(
            CurrentUserId, request.Query, request.Date, cancellationToken);

        if (!Succeeded(result.Status))
        {
            return Fail(result.Status, result.Message);
        }

        return Ok(result.Data);
    }
    [HttpGet("history")]
    public async Task<IActionResult> GetChatHistory(CancellationToken cancellationToken)
    {
        List<ChatMessageDto> history = await llmService.GetChatHistoryAsync(CurrentUserId, cancellationToken);
        return Ok(history);
    }

    [HttpPost("clear-chat-history")]
    public async Task<IActionResult> ClearChatHistory(CancellationToken cancellationToken)
    {
        await llmService.ClearChatHistoryAsync(CurrentUserId, cancellationToken);
        return Ok(new { message = "Chat history cleared." });
    }
}