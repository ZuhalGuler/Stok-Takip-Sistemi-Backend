using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StokTakibi.API.DTOs.Auth;
using StokTakibi.API.DTOs.Common;
using StokTakibi.API.Interfaces;
using System.Security.Claims;

namespace StokTakibi.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<LoginResponseDto>>> Login([FromBody] LoginDto dto)
    {
        var response = await _authService.LoginAsync(dto);
        if (response == null)
        {
            return Unauthorized(new ApiResponse<LoginResponseDto>
            {
                Success = false,
                Message = "Geçersiz e-posta/kullanıcı adı veya şifre."
            });
        }

        return Ok(new ApiResponse<LoginResponseDto>
        {
            Success = true,
            Message = "Giriş başarılı.",
            Data = response
        });
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<ActionResult<ApiResponse<object>>> Logout()
    {
        var userId = GetCurrentUserId();
        await _authService.LogoutAsync(userId);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Çıkış başarılı."
        });
    }

    [HttpPost("refresh-token")]
    public async Task<ActionResult<ApiResponse<LoginResponseDto>>> RefreshToken([FromBody] RefreshTokenDto dto)
    {
        var response = await _authService.RefreshTokenAsync(dto);
        if (response == null)
        {
            return BadRequest(new ApiResponse<LoginResponseDto>
            {
                Success = false,
                Message = "Geçersiz refresh token."
            });
        }

        return Ok(new ApiResponse<LoginResponseDto>
        {
            Success = true,
            Message = "Token yenilendi.",
            Data = response
        });
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<ApiResponse<CurrentUserDto>>> GetCurrentUser()
    {
        var userId = GetCurrentUserId();
        var user = await _authService.GetCurrentUserAsync(userId);
        if (user == null)
        {
            return NotFound(new ApiResponse<CurrentUserDto>
            {
                Success = false,
                Message = "Kullanıcı bulunamadı."
            });
        }

        return Ok(new ApiResponse<CurrentUserDto>
        {
            Success = true,
            Message = "Kullanıcı bilgileri getirildi.",
            Data = user
        });
    }

    [Authorize]
    [HttpPut("change-password")]
    public async Task<ActionResult<ApiResponse<object>>> ChangePassword([FromBody] ChangePasswordDto dto)
    {
        var userId = GetCurrentUserId();
        var result = await _authService.ChangePasswordAsync(userId, dto);
        if (!result)
        {
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Mevcut şifre hatalı veya şifre değiştirilemedi."
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Şifre başarıyla değiştirildi."
        });
    }

    [Authorize]
    [HttpPut("profile")]
    public async Task<ActionResult<ApiResponse<CurrentUserDto>>> UpdateProfile([FromBody] UpdateProfileDto dto)
    {
        var userId = GetCurrentUserId();
        var user = await _authService.UpdateProfileAsync(userId, dto);
        if (user == null)
        {
            return NotFound(new ApiResponse<CurrentUserDto>
            {
                Success = false,
                Message = "Kullanıcı bulunamadı."
            });
        }

        return Ok(new ApiResponse<CurrentUserDto>
        {
            Success = true,
            Message = "Profil başarıyla güncellendi.",
            Data = user
        });
    }

    private int GetCurrentUserId()
    {
        var claim = User.FindFirst("UserId")
                    ?? User.FindFirst(ClaimTypes.NameIdentifier)
                    ?? User.FindFirst("sub");

        if (claim != null && int.TryParse(claim.Value, out var userId))
        {
            return userId;
        }

        return 0;
    }
}