namespace StokTakibi.API.DTOs.StockMovement;

public class UpdateStockMovementDto
{
    public int? SourceWarehouseId { get; set; }

    public int? TargetWarehouseId { get; set; }

    public string? MovementType { get; set; }

    public int Quantity { get; set; }

    public decimal? UnitPrice { get; set; }

    public decimal? TotalPrice { get; set; }

    public string? InvoiceNo { get; set; }

    public string? ReferenceNo { get; set; }

    public string? Description { get; set; }

    public DateTime? MovementDate { get; set; }

    public string? ApprovalStatus { get; set; }

    public bool? IsActive { get; set; }
}