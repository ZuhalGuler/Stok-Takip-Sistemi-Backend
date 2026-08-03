namespace StokTakibi.API.DTOs.Dashboard;

public class WarehouseStockDto
{
    public int WarehouseId { get; set; }

    public string WarehouseName { get; set; } = string.Empty;

    public int TotalStockQuantity { get; set; }

    public int ProductCount { get; set; }
}
