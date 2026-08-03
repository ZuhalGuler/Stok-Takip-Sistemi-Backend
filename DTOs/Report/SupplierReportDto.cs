namespace StokTakibi.API.DTOs.Report;

public class SupplierReportDto
{
    public int CompanyId { get; set; }

    public string? CompanyName { get; set; }

    public int SupplierId { get; set; }

    public string SupplierName { get; set; } = string.Empty;

    public int OrderCount { get; set; }
}
