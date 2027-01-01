namespace DailyTaskPlanner.Common.DTOs;

public class QueryLLMRequestDto
{
    public required string Query { get; set; }
    public DateOnly? Date { get; set; }
}