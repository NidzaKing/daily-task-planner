using DailyTaskPlanner.Business.Mappings;
using DailyTaskPlanner.Business.Services.Interfaces;
using DailyTaskPlanner.Common;
using DailyTaskPlanner.Common.DTOs;
using DailyTaskPlanner.Common.Enums;
using DailyTaskPlanner.Data;
using DailyTaskPlanner.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DailyTaskPlanner.Business.Services;

public class UsersService(
    AppDbContext context,
    IPasswordHasher<User> passwordHasher,
    ILogger<UsersService> logger) : IUsersService
{
    public async Task<ResultPackage<UserResponseDto>> CreateUserAsync(CreateUserDto newUser)
    {
        if (await context.Users.AnyAsync(u => u.Username == newUser.Username))
        {
            return new(ResultStatus.Conflict, "User with that username already exists");
        }

        if (await context.Users.AnyAsync(u => u.Email == newUser.Email))
        {
            return new(ResultStatus.Conflict, "User with that email already exists");
        }

        var user = new User
        {
            Name = newUser.Name,
            LastName = newUser.LastName,
            Username = newUser.Username,
            Email = newUser.Email,
            PasswordHash = string.Empty // popunjava se odmah ispod
        };
        user.PasswordHash = passwordHasher.HashPassword(user, newUser.Password);

        context.Users.Add(user);

        try
        {
            await context.SaveChangesAsync();
            return new(user.ToResponseDto(), ResultStatus.Created, "User created successfully");
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Failed to save new user {Username}", newUser.Username);
            return new(ResultStatus.InternalServerError, "Error saving to database");
        }
    }

    public async Task<UserResponseDto?> GetUserAsync(int id)
    {
        User? user = await context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
        return user?.ToResponseDto();
    }

    public async Task<List<UserResponseDto>> GetAllUsersAsync()
    {
        List<User> users = await context.Users.AsNoTracking().ToListAsync();
        return users.Select(u => u.ToResponseDto()).ToList();
    }

    public async Task<ResultPackage<bool>> UpdateUserAsync(int id, UpdateUserDto updatedUser)
    {
        User? user = await context.Users.FindAsync(id);
        if (user is null)
        {
            return new(false, ResultStatus.NotFound, $"User with ID {id} not found");
        }

        if (await context.Users.AnyAsync(u => u.Id != id && u.Username == updatedUser.Username))
        {
            return new(false, ResultStatus.Conflict, "Username is already taken");
        }

        if (await context.Users.AnyAsync(u => u.Id != id && u.Email == updatedUser.Email))
        {
            return new(false, ResultStatus.Conflict, "Email is already taken");
        }

        user.Name = updatedUser.Name;
        user.LastName = updatedUser.LastName;
        user.Username = updatedUser.Username;
        user.Email = updatedUser.Email;

        try
        {
            await context.SaveChangesAsync();
            return new(true, ResultStatus.OK, "User updated successfully");
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Failed to update user {UserId}", id);
            return new(false, ResultStatus.InternalServerError, "Error saving to database");
        }
    }

    public async Task<UserResponseDto?> SearchUserAsync(string? username, string? email)
    {
        User? user = await context.Users.AsNoTracking().FirstOrDefaultAsync(u =>
            (username != null && u.Username == username) ||
            (email != null && u.Email == email));

        return user?.ToResponseDto();
    }
}