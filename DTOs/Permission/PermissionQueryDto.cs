using StokTakibi.API.DTOs.Common;

namespace StokTakibi.API.DTOs.Permission;

public class PermissionQueryDto : PaginationParams
{
    public string? Search { get; set; }

    public string? ModuleName { get; set; }

    public bool? IsActive { get; set; }

    public string? SortBy { get; set; } = "permission_name";

    public bool Desc { get; set; } = false;
}
