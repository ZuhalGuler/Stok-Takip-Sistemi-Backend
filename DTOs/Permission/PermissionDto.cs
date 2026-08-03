namespace StokTakibi.API.DTOs.Permission;

public class PermissionDto
{
    public int Id { get; set; }

    public string PermissionCode { get; set; } = string.Empty;

    public string PermissionName { get; set; } = string.Empty;

    public string ModuleName { get; set; } = string.Empty;

    public string? Description { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }
}
