using StokTakibi.API.DTOs.Common;

namespace StokTakibi.API.DTOs.Supplier;

public class SupplierQueryDto : PaginationParams
{
    public string? Search { get; set; }

    public int? CompanyId { get; set; }

    public bool? IsActive { get; set; }

    public string? City { get; set; }

    public string? SortBy { get; set; }
}