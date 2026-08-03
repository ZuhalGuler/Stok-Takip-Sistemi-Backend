namespace StokTakibi.API.DTOs.Report;

public class StockReportDto
{
    public int ProductStockId { get; set; }

    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public string ProductCode { get; set; } = string.Empty;

    public int WarehouseId { get; set; }

    public string WarehouseName { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public int? ReservedQuantity { get; set; }

    public int? DamagedQuantity { get; set; }

    public int? CriticalStockLevel { get; set; }

    public bool IsCritical { get; set; }
}
