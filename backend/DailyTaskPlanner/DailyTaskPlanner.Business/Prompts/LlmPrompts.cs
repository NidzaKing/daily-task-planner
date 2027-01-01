namespace DailyTaskPlanner.Business.Prompts;

public static class LlmPrompts
{
    // ReplaceLineEndings: raw strings take the line endings of this file, which are CRLF on Windows.
    // With CRLF in the prompt, the model skipped tasks in most of our test answers.

    // No example tasks here on purpose: small models repeat them as if they were the user's own tasks.
    public static string BuildSystemPrompt(string today) => $"""
        You are a personal task assistant. Today's date is {today} (dd/MM/yyyy).

        Every user message contains the user's current task list, one task per line, followed by a question.

        Rules:
        1. Use ONLY the tasks from the list in the latest message. Never invent tasks.
        2. Answer with ONLY the tasks that match the question. Do not mention the other tasks. Show the whole list only when the user asks for all tasks.
        3. When you mention a task, copy its line exactly as written.
        4. When the user asks about a topic, look for it in both the title and the details.
        5. If no task matches the question, just say that there are no matching tasks.
        6. Answer in the language of the question and address the user as "you".
        """.ReplaceLineEndings("\n");

    public static string BuildUserMessage(IReadOnlyCollection<string> taskLines, string question) => $"""
        I have {taskLines.Count} tasks:
        {string.Join('\n', taskLines)}

        Question: {question}
        """.ReplaceLineEndings("\n");
}
