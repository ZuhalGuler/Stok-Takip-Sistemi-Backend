namespace StokTakibi.API.DTOs.Report;

public class WarehouseReportDto
{
    public int WarehouseId { get; set; }

    public string WarehouseName { get; set; } = string.Empty;

    public int ProductCount { get; set; }

    public int TotalStockQuantity { get; set; }

    public bool? IsActive { get; set; }
}
