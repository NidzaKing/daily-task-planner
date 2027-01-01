using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using DailyTaskPlanner.Business.Services.Interfaces;
using DailyTaskPlanner.Business.Settings;
using DailyTaskPlanner.Common;
using DailyTaskPlanner.Common.DTOs;
using DailyTaskPlanner.Common.Enums;
using DailyTaskPlanner.Data;
using DailyTaskPlanner.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace DailyTaskPlanner.Business.Services;

public class AuthService(
    AppDbContext context,
    IPasswordHasher<User> passwordHasher,
    IEmailService emailService,
    IOptions<JwtSettings> jwtOptions) : IAuthService
{
    private readonly JwtSettings _jwt = jwtOptions.Value;

    public async Task<LoginResponseDto?> LoginAsync(LoginUserDto request)
    {
        User? user = await context.Users.FirstOrDefaultAsync(u => u.Username == request.Username);
        if (user is null)
        {
            return null;
        }

        PasswordVerificationResult verification =
            passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (verification == PasswordVerificationResult.Failed)
        {
            return null;
        }

        var refreshToken = new RefreshToken
        {
            UserId = user.Id,
            Token = GenerateRefreshToken(),
            ExpiresOnUtc = DateTime.UtcNow.AddDays(_jwt.RefreshTokenDays)
        };

        context.RefreshTokens.Add(refreshToken);
        await context.SaveChangesAsync();

        return new LoginResponseDto
        {
            UserId = user.Id,
            AccessToken = CreateAccessToken(user),
            RefreshToken = refreshToken.Token
        };
    }

    public async Task<ResultPackage<bool>> LogoutAsync(string refreshToken)
    {
        RefreshToken? token = await context.RefreshTokens
            .FirstOrDefaultAsync(r => r.Token == refreshToken);

        if (token is null)
        {
            return new(false, ResultStatus.BadRequest, "Invalid refresh token");
        }

        context.RefreshTokens.Remove(token);
        await context.SaveChangesAsync();

        return new(true, ResultStatus.OK, "Logged out successfully");
    }

    public async Task<ResultPackage<TokenResponseDto>> RefreshTokensAsync(RefreshTokenRequestDto request)
    {
        RefreshToken? stored = await context.RefreshTokens
            .Include(r => r.User)
            .FirstOrDefaultAsync(r => r.Token == request.RefreshToken);

        if (stored is null ||
            stored.UserId != request.UserId ||
            stored.ExpiresOnUtc < DateTime.UtcNow)
        {
            return new(ResultStatus.Unauthorized, "Invalid or expired refresh token");
        }

        // Rotacija: svaki refresh token se može upotrebiti samo jednom.
        stored.Token = GenerateRefreshToken();
        stored.ExpiresOnUtc = DateTime.UtcNow.AddDays(_jwt.RefreshTokenDays);
        await context.SaveChangesAsync();

        var response = new TokenResponseDto
        {
            AccessToken = CreateAccessToken(stored.User),
            RefreshToken = stored.Token
        };

        return new(response, ResultStatus.OK, "Tokens refreshed");
    }

    public async Task ResetPasswordAsync(string email)
    {
        User? user = await context.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (user is null)
        {
            return;
        }

        string newPassword = RandomNumberGenerator.GetString(
            "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789", 12);

        // Prvo mejl: ako slanje ne uspe, lozinka ostaje nepromenjena.
        await emailService.SendEmailAsync(
            user.Email,
            "Your Password Has Been Reset",
            $"Your new temporary password is: {newPassword}\n\nPlease change this password after logging in.");

        user.PasswordHash = passwordHasher.HashPassword(user, newPassword);

        List<RefreshToken> sessions = await context.RefreshTokens
            .Where(r => r.UserId == user.Id)
            .ToListAsync();
        context.RefreshTokens.RemoveRange(sessions);

        await context.SaveChangesAsync();
    }

    private string CreateAccessToken(User user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));

        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Name, user.Username)
            }),
            Issuer = _jwt.Issuer,
            Audience = _jwt.Audience,
            Expires = DateTime.UtcNow.AddMinutes(_jwt.AccessTokenMinutes),
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        };

        return new JsonWebTokenHandler().CreateToken(descriptor);
    }

    private static string GenerateRefreshToken() =>
        Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
}