using StokTakibi.API.DTOs.Common;

namespace StokTakibi.API.DTOs.PurchaseOrder;

public class PurchaseOrderQueryDto : PaginationParams
{
    public string? Search { get; set; }

    public int? CompanyId { get; set; }

    public int? SupplierId { get; set; }

    public string? Status { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public string? SortBy { get; set; } = "order_date";

    public bool Desc { get; set; } = true;
}