using StokTakibi.API.DTOs.Common;

namespace StokTakibi.API.DTOs.Category;

public class CategoryQueryDto : PaginationParams
{
    public string? Search { get; set; }

    public int? CompanyId { get; set; }

    public bool? IsActive { get; set; }

    public string? SortBy { get; set; }
}