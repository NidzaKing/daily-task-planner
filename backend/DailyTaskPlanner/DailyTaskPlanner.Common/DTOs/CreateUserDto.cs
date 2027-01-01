using System.ComponentModel.DataAnnotations;

namespace DailyTaskPlanner.Common.DTOs;

public class CreateUserDto
{
    public string? Name { get; set; }
    public string? LastName { get; set; }
    public required string Username { get; set; }

    [EmailAddress]
    public required string Email { get; set; }

    public required string Password { get; set; }
}