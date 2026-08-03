using AutoMapper;
using StokTakibi.API.DTOs.Auth;
using StokTakibi.API.Interfaces;
using StokTakibi.API.Models;

namespace StokTakibi.API.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly JwtService _jwtService;
    private readonly PasswordService _passwordService;
    private readonly IMapper _mapper;

    public AuthService(
        IUserRepository userRepository,
        JwtService jwtService,
        PasswordService passwordService,
        IMapper mapper)
    {
        _userRepository = userRepository;
        _jwtService = jwtService;
        _passwordService = passwordService;
        _mapper = mapper;
    }

    public async Task<LoginResponseDto?> LoginAsync(LoginDto dto)
    {
        var user = await _userRepository.GetByEmailAsync(dto.Email)
                   ?? await _userRepository.GetByUsernameAsync(dto.Email);

        if (user == null || user.is_active != true)
        {
            return null;
        }

        var isPasswordValid = _passwordService.Verify(dto.Password, user.password_hash);
        if (!isPasswordValid)
        {
            return null;
        }

        user.last_login = DateTime.Now;
        await _userRepository.UpdateAsync(user);
        await _userRepository.SaveAsync();

        var token = _jwtService.GenerateToken(user);

        return new LoginResponseDto
        {
            Token = token,
            RefreshToken = Guid.NewGuid().ToString("N"),
            Expiration = DateTime.Now.AddHours(2),
            UserId = user.id,
            Username = user.username,
            Email = user.email,
            FullName = $"{user.first_name} {user.last_name}",
            CompanyId = user.company_id,
            CompanyName = user.company?.company_name,
            RoleId = user.role_id,
            RoleName = user.role?.role_name
        };
    }

    public async Task<bool> LogoutAsync(int userId)
    {
        await Task.CompletedTask;
        return true;
    }

    public async Task<LoginResponseDto?> RefreshTokenAsync(RefreshTokenDto dto)
    {
        await Task.CompletedTask;
        return null;
    }

    public async Task<CurrentUserDto?> GetCurrentUserAsync(int userId)
    {
        var user = await _userRepository.GetByIdWithDetailsAsync(userId);
        if (user == null)
            return null;

        return new CurrentUserDto
        {
            Id = user.id,
            CompanyId = user.company_id,
            CompanyName = user.company?.company_name,
            RoleId = user.role_id,
            RoleName = user.role?.role_name,
            Username = user.username,
            Email = user.email,
            FirstName = user.first_name,
            LastName = user.last_name,
            Phone = user.phone,
            ProfilePhoto = user.profile_photo,
            IsActive = user.is_active,
            LastLogin = user.last_login
        };
    }

    public async Task<bool> ChangePasswordAsync(int userId, ChangePasswordDto dto)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
            return false;

        var isPasswordValid = _passwordService.Verify(dto.CurrentPassword, user.password_hash);
        if (!isPasswordValid)
            return false;

        user.password_hash = _passwordService.Hash(dto.NewPassword);
        user.updated_at = DateTime.Now;

        await _userRepository.UpdateAsync(user);
        await _userRepository.SaveAsync();

        return true;
    }

    public async Task<CurrentUserDto?> UpdateProfileAsync(int userId, UpdateProfileDto dto)
    {
        var user = await _userRepository.GetByIdWithDetailsAsync(userId);
        if (user == null)
            return null;

        user.first_name = dto.FirstName;
        user.last_name = dto.LastName;
        user.email = dto.Email;
        user.phone = dto.Phone;
        user.profile_photo = dto.ProfilePhoto;
        user.updated_at = DateTime.Now;

        await _userRepository.UpdateAsync(user);
        await _userRepository.SaveAsync();

        return new CurrentUserDto
        {
            Id = user.id,
            CompanyId = user.company_id,
            CompanyName = user.company?.company_name,
            RoleId = user.role_id,
            RoleName = user.role?.role_name,
            Username = user.username,
            Email = user.email,
            FirstName = user.first_name,
            LastName = user.last_name,
            Phone = user.phone,
            ProfilePhoto = user.profile_photo,
            IsActive = user.is_active,
            LastLogin = user.last_login
        };
    }
}
