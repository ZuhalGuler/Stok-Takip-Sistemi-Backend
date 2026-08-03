namespace StokTakibi.API.DTOs.User;

public class UpdateUserDto
{
    public int Id { get; set; }

    public int CompanyId { get; set; }

    public int RoleId { get; set; }

    public string Username { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string? Phone { get; set; }

    public bool? IsActive { get; set; }
}