using StokTakibi.API.DTOs.Common;

namespace StokTakibi.API.DTOs.Role;

public class RoleQueryDto : PaginationParams
{
    public string? Search { get; set; }

    public bool? IsActive { get; set; }

    public string? SortBy { get; set; } = "role_name";

    public bool Desc { get; set; } = false;
}
