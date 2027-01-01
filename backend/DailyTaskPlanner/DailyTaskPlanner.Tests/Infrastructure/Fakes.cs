using DailyTaskPlanner.Business.Services.Interfaces;
using Microsoft.Extensions.AI;

namespace DailyTaskPlanner.Tests.Infrastructure;

public sealed class FakeEmailService : IEmailService
{
    public List<string> Recipients { get; } = [];

    public Task SendEmailAsync(string recipient, string subject, string body)
    {
        Recipients.Add(recipient);
        return Task.CompletedTask;
    }
}

/// <summary>Remembers what was sent to the model and always gives the same answer.</summary>
public sealed class FakeChatClient : IChatClient
{
    public List<ChatMessage> LastMessages { get; private set; } = [];

    public Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        LastMessages = messages.ToList();
        return Task.FromResult(new ChatResponse(new ChatMessage(ChatRole.Assistant, "Fake answer")));
    }

    public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default) =>
        throw new NotSupportedException();

    public object? GetService(Type serviceType, object? serviceKey = null) => null;

    public void Dispose()
    {
    }
}
