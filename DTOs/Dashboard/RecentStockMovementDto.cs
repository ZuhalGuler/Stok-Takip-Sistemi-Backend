namespace StokTakibi.API.DTOs.Dashboard;

public class RecentStockMovementDto
{
    public int Id { get; set; }

    public string MovementNo { get; set; } = string.Empty;

    public string ProductName { get; set; } = string.Empty;

    public string? SourceWarehouseName { get; set; }

    public string? TargetWarehouseName { get; set; }

    public string UserName { get; set; } = string.Empty;

    public string MovementType { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public DateTime? MovementDate { get; set; }
}
