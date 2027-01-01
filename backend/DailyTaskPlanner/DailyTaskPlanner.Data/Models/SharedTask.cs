namespace DailyTaskPlanner.Data.Models;

public class SharedTask
{
    public int DailyTaskId { get; set; }
    public DailyTask DailyTask { get; set; } = null!;

    // Vlasnik zadatka, onaj ko deli
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    // Korisnik sa kojim je zadatak podeljen
    public int FriendId { get; set; }
    public User Friend { get; set; } = null!;
}