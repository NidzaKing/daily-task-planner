using System.ComponentModel.DataAnnotations;

namespace DailyTaskPlanner.Common.DTOs;

public class LogoutRequestDto
{
    [Required]
    public required string RefreshToken { get; set; }
}