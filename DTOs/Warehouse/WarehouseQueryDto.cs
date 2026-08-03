using StokTakibi.API.DTOs.Common;

namespace StokTakibi.API.DTOs.Warehouse;

public class WarehouseQueryDto : PaginationParams
{
    public string? Search { get; set; }

    public int? CompanyId { get; set; }

    public string? WarehouseType { get; set; }

    public bool? IsActive { get; set; }

    public string? SortBy { get; set; }
}