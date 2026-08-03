namespace StokTakibi.API.DTOs.Report;

public class CompanyReportDto
{
    public int CompanyId { get; set; }

    public string CompanyName { get; set; } = string.Empty;

    public int UserCount { get; set; }

    public int WarehouseCount { get; set; }

    public int ProductCount { get; set; }
}
