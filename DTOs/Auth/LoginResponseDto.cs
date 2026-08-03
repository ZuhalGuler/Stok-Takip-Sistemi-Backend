namespace StokTakibi.API.DTOs.Auth;

public class LoginResponseDto
{
    public string Token { get; set; } = string.Empty;

    public string RefreshToken { get; set; } = string.Empty;

    public DateTime Expiration { get; set; }

    public int UserId { get; set; }

    public string Username { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public int CompanyId { get; set; }

    public string? CompanyName { get; set; }

    public int RoleId { get; set; }

    public string? RoleName { get; set; }
}
