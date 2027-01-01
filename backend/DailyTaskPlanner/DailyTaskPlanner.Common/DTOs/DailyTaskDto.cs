namespace DailyTaskPlanner.Common.DTOs;

public class DailyTaskDto
{
    public required string Title { get; set; }
    public string? Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsUrgent { get; set; }
}