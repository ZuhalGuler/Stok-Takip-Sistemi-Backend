namespace StokTakibi.API.DTOs.PurchaseOrder;

public class UpdatePurchaseOrderDto
{
    public DateOnly? ExpectedDate { get; set; }

    public string? Status { get; set; }

    public decimal? TotalAmount { get; set; }
}