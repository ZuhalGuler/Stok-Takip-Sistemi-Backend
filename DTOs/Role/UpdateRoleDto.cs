using System.ComponentModel.DataAnnotations;

namespace StokTakibi.API.DTOs.Role;

public class UpdateRoleDto
{
    [Required]
    public string RoleCode { get; set; } = string.Empty;

    [Required]
    public string RoleName { get; set; } = string.Empty;

    public string? Description { get; set; }

    public bool? IsActive { get; set; }
}
