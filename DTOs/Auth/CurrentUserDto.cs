namespace StokTakibi.API.DTOs.Auth;

public class CurrentUserDto
{
    public int Id { get; set; }

    public int CompanyId { get; set; }

    public string? CompanyName { get; set; }

    public int RoleId { get; set; }

    public string? RoleName { get; set; }

    public string Username { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string? Phone { get; set; }

    public string? ProfilePhoto { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? LastLogin { get; set; }
}
