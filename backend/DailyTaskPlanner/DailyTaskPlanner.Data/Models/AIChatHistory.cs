using System.ComponentModel.DataAnnotations;

namespace DailyTaskPlanner.Data.Models;

public class AIChatHistory
{
    public int Id { get; set; }

    [MaxLength(20)]
    public required string Role { get; set; } // "user" ili "assistant"

    public required string Content { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public bool IsDeleted { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;
}