using System.ComponentModel.DataAnnotations;

namespace DailyTaskPlanner.Data.Models;

public class User
{
    public int Id { get; set; }

    [MaxLength(100)]
    public string? Name { get; set; }

    [MaxLength(100)]
    public string? LastName { get; set; }

    [MaxLength(50)]
    public required string Username { get; set; }

    [MaxLength(256), EmailAddress]
    public required string Email { get; set; }

    public required string PasswordHash { get; set; }

    public ICollection<DailyTask> OwnedTasks { get; set; } = [];
    public ICollection<SharedTask> TasksSharedByMe { get; set; } = [];
    public ICollection<SharedTask> TasksSharedWithMe { get; set; } = [];
}