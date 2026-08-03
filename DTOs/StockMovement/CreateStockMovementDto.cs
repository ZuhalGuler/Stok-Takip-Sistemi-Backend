namespace StokTakibi.API.DTOs.StockMovement;

public class CreateStockMovementDto
{
    public string MovementNo { get; set; } = string.Empty;

    public int ProductId { get; set; }

    public int? SourceWarehouseId { get; set; }

    public int? TargetWarehouseId { get; set; }

    public int UserId { get; set; }

    public string MovementType { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public decimal? UnitPrice { get; set; }

    public decimal? TotalPrice { get; set; }

    public string? InvoiceNo { get; set; }

    public string? ReferenceNo { get; set; }

    public string? Description { get; set; }

    public DateTime? MovementDate { get; set; }

    public string? ApprovalStatus { get; set; }

    public bool? IsActive { get; set; } = true;
}