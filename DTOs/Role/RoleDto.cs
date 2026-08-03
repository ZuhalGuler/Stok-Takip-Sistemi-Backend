namespace StokTakibi.API.DTOs.Role;

public class RoleDto
{
    public int Id { get; set; }

    public string RoleCode { get; set; } = string.Empty;

    public string RoleName { get; set; } = string.Empty;

    public string? Description { get; set; }

    public bool? IsSystemRole { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int UserCount { get; set; }
}
