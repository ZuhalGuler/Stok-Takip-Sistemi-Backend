namespace StokTakibi.API.DTOs.Dashboard;

public class TopProductDto
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public string ProductCode { get; set; } = string.Empty;

    public int TotalQuantity { get; set; }

    public decimal? TotalAmount { get; set; }
}
