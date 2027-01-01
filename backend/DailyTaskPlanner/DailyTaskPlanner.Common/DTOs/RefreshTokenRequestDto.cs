namespace DailyTaskPlanner.Common.DTOs;

public class RefreshTokenRequestDto
{
    public int UserId { get; set; }
    public required string RefreshToken { get; set; }
}