using System.ComponentModel.DataAnnotations;

namespace DailyTaskPlanner.Data.Models;

public class DailyTask
{
    public int Id { get; set; }

    [MaxLength(200)]
    public required string Title { get; set; }

    [MaxLength(1000)]
    public string? Description { get; set; }

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsUrgent { get; set; }
    public bool IsActive { get; set; } = true;

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public ICollection<SharedTask> SharedWith { get; set; } = [];
}