namespace DailyTaskPlanner.Common.DTOs;

public class DailyTaskResponseDto
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public string? Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsUrgent { get; set; }
    public bool IsActive { get; set; }
    public int UserId { get; set; }
}