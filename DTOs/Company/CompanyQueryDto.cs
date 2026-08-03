using StokTakibi.API.DTOs.Common;

namespace StokTakibi.API.DTOs.Company;

public class CompanyQueryDto : PaginationParams
{
    public string? Search { get; set; }

    public int? HoldingId { get; set; }

    public bool? IsActive { get; set; }

    public string? City { get; set; }

    public string? SortBy { get; set; }
}