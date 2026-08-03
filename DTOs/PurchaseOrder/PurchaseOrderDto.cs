namespace StokTakibi.API.DTOs.PurchaseOrder;

public class PurchaseOrderDto
{
    public int Id { get; set; }

    public int CompanyId { get; set; }

    public string CompanyName { get; set; } = string.Empty;

    public int SupplierId { get; set; }

    public string SupplierName { get; set; } = string.Empty;

    public string OrderNo { get; set; } = string.Empty;

    public DateOnly? OrderDate { get; set; }

    public DateOnly? ExpectedDate { get; set; }

    public string? Status { get; set; }

    public decimal? TotalAmount { get; set; }

    public int? CreatedBy { get; set; }

    public string? CreatedByName { get; set; }

    public DateTime? CreatedAt { get; set; }

    public List<PurchaseOrderItemDto> Items { get; set; } = new();
}