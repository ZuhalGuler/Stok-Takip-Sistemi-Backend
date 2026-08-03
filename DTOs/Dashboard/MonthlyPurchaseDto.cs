namespace StokTakibi.API.DTOs.Dashboard;

public class MonthlyPurchaseDto
{
    public int Year { get; set; }

    public int Month { get; set; }

    public string MonthName { get; set; } = string.Empty;

    public int OrderCount { get; set; }

    public decimal TotalAmount { get; set; }
}
