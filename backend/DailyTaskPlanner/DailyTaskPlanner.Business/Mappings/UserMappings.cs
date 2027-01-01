using DailyTaskPlanner.Common.DTOs;
using DailyTaskPlanner.Data.Models;

namespace DailyTaskPlanner.Business.Mappings;

public static class UserMappings
{
    public static UserResponseDto ToResponseDto(this User user) => new()
    {
        Id = user.Id,
        Name = user.Name,
        LastName = user.LastName,
        Username = user.Username,
        Email = user.Email
    };
}