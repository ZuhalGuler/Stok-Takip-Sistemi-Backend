using StokTakibi.API.DTOs.Dashboard;

namespace StokTakibi.API.DTOs.Report;

public class DashboardReportDto
{
    public int TotalHoldings { get; set; }

    public int TotalCompanies { get; set; }

    public int TotalUsers { get; set; }

    public int TotalProducts { get; set; }

    public int TotalWarehouses { get; set; }

    public int TotalSuppliers { get; set; }

    public int TotalCustomers { get; set; }

    public int CriticalStockCount { get; set; }

    public List<RecentStockMovementDto> RecentStockMovements { get; set; } = new();
}
