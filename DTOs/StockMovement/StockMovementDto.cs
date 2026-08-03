namespace StokTakibi.API.DTOs.StockMovement;

public class StockMovementDto
{
    public int Id { get; set; }

    public string MovementNo { get; set; } = string.Empty;

    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public int? SourceWarehouseId { get; set; }

    public string? SourceWarehouseName { get; set; }

    public int? TargetWarehouseId { get; set; }

    public string? TargetWarehouseName { get; set; }

    public int UserId { get; set; }

    public string UserName { get; set; } = string.Empty;

    public string MovementType { get; set; } = string.Empty;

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