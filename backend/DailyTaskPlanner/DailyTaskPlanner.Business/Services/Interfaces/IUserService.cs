using DailyTaskPlanner.Common;
using DailyTaskPlanner.Common.DTOs;

namespace DailyTaskPlanner.Business.Services.Interfaces;

public interface IUsersService
{
    Task<ResultPackage<UserResponseDto>> CreateUserAsync(CreateUserDto newUser);
    Task<UserResponseDto?> GetUserAsync(int id);
    Task<List<UserResponseDto>> GetAllUsersAsync();
    Task<ResultPackage<bool>> UpdateUserAsync(int id, UpdateUserDto updatedUser);
    Task<UserResponseDto?> SearchUserAsync(string? username, string? email);
}