using StokTakibi.API.DTOs.Common;

namespace StokTakibi.API.DTOs.Product;

public class ProductQueryDto : PaginationParams
{
    public string? Search { get; set; }

    public int? CompanyId { get; set; }

    public int? CategoryId { get; set; }

    public int? BrandId { get; set; }

    public bool? IsActive { get; set; }

    public string? SortBy { get; set; }
}