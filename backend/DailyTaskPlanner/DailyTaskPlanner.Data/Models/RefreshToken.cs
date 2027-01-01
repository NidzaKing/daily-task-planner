namespace DailyTaskPlanner.Data.Models;

public class RefreshToken
{
    public int Id { get; set; }
    public required string Token { get; set; }
    public DateTime ExpiresOnUtc { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;
}