using DailyTaskPlanner.Common;
using DailyTaskPlanner.Common.DTOs;

namespace DailyTaskPlanner.Business.Services.Interfaces;

public interface IAuthService
{
    Task<LoginResponseDto?> LoginAsync(LoginUserDto request);
    Task<ResultPackage<bool>> LogoutAsync(string refreshToken);
    Task<ResultPackage<TokenResponseDto>> RefreshTokensAsync(RefreshTokenRequestDto request);
    Task ResetPasswordAsync(string email);
}