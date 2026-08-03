using StokTakibi.API.DTOs.Auth;

namespace StokTakibi.API.Interfaces;

public interface IAuthService
{
    Task<LoginResponseDto?> LoginAsync(LoginDto dto);

    Task<bool> LogoutAsync(int userId);

    Task<LoginResponseDto?> RefreshTokenAsync(RefreshTokenDto dto);

    Task<CurrentUserDto?> GetCurrentUserAsync(int userId);

    Task<bool> ChangePasswordAsync(int userId, ChangePasswordDto dto);

    Task<CurrentUserDto?> UpdateProfileAsync(int userId, UpdateProfileDto dto);
}
