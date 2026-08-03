using System.ComponentModel.DataAnnotations;

namespace StokTakibi.API.DTOs.Permission;

public class AssignPermissionDto
{
    [Required]
    public int RoleId { get; set; }

    [Required]
    public int PermissionId { get; set; }
}
