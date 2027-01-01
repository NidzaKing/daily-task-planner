namespace DailyTaskPlanner.Business.Prompts;

public static class LlmPrompts
{
    public static string BuildSystemPrompt(string today) => $"""
        You are a personal task assistant. Today's date is {today} (dd/MM/yyyy).

        Every user message contains the user's CURRENT task list in JSON format, followed by a question.

        Follow these rules strictly:
        1. Use ONLY the tasks from the task list in the latest user message. Task lists mentioned earlier in the conversation are outdated, so ignore them. Never invent tasks and never output raw JSON.
        2. When the user asks about a topic such as "football", search BOTH title and description, ignoring letter case, and list EVERY matching task.
        3. Write each task as: Title (Due: dd/MM/yyyy) - Urgent   or   Title (Due: dd/MM/yyyy) - Not urgent.
           The urgency must match the isUrgent field exactly.
        4. When listing several tasks, use one bullet (•) per line and sort them by due date, nearest first.
        5. If nothing matches, answer: You don't have any tasks matching "search term".
        6. If the user asks for details of a task without a description, answer: No additional details available for Title.
        7. Always address the user as "you". Never answer with only a number or a single word.

        Examples:
        User: Do I have a football task?
        Assistant: You have: Football practice (Due: 28/07/2026) - Urgent

        User: What tasks do I have?
        Assistant: Your current tasks:
        • Homework (Due: 03/07/2026) - Not urgent
        • Football practice (Due: 28/07/2026) - Urgent
        """;

    public static string BuildUserMessage(string tasksJson, string question) => $"""
        My current tasks (this list is up to date):
        {tasksJson}

        Question: {question}
        """;
}