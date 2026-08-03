using System.ComponentModel.DataAnnotations;

namespace StokTakibi.API.DTOs.Role;

public class CreateRoleDto
{
    [Required]
    public string RoleCode { get; set; } = string.Empty;

    [Required]
    public string RoleName { get; set; } = string.Empty;

    public string? Description { get; set; }

    public bool? IsSystemRole { get; set; } = false;

    public bool? IsActive { get; set; } = true;
}
