namespace DailyTaskPlanner.Common.DTOs;

public class UserResponseDto
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? LastName { get; set; }
    public required string Username { get; set; }
    public required string Email { get; set; }
}