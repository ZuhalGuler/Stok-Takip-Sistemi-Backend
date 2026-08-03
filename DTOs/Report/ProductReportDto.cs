namespace StokTakibi.API.DTOs.Report;

public class ProductReportDto
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public string ProductCode { get; set; } = string.Empty;

    public string? CategoryName { get; set; }

    public string? BrandName { get; set; }

    public int TotalStockQuantity { get; set; }

    public int WarehouseCount { get; set; }
}
