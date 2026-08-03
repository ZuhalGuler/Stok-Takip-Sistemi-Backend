namespace StokTakibi.API.DTOs.PurchaseOrder;

public class CreatePurchaseOrderItemDto
{
    public int ProductId { get; set; }

    public int Quantity { get; set; }

    public decimal? UnitPrice { get; set; }

    public decimal? TotalPrice { get; set; }
}
