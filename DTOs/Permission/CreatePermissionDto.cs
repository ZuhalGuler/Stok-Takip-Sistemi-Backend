using System.ComponentModel.DataAnnotations;

namespace StokTakibi.API.DTOs.Permission;

public class CreatePermissionDto
{
    [Required]
    public string PermissionCode { get; set; } = string.Empty;

    [Required]
    public string PermissionName { get; set; } = string.Empty;

    [Required]
    public string ModuleName { get; set; } = string.Empty;

    public string? Description { get; set; }

    public bool? IsActive { get; set; } = true;
}
