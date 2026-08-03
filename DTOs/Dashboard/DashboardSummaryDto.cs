namespace StokTakibi.API.DTOs.Dashboard;

public sealed class DashboardSummaryDto
{
    public int TotalHoldings { get; init; }
    public int TotalCompanies { get; init; }
    public int ActiveCompanies { get; init; }
    public int PassiveCompanies { get; init; }
    public int TotalUsers { get; init; }
    public int ActiveUsers { get; init; }
    public int PassiveUsers { get; init; }
    public int TotalWarehouses { get; init; }
    public int TotalProducts { get; init; }
    public int TotalCategories { get; init; }
    public int TotalBrands { get; init; }
    public int TotalSuppliers { get; init; }
    public int TotalStockMovements { get; init; }
    public int CriticalStockProducts { get; init; }
    public int TodayStockMovements { get; init; }
    public int Last7DaysStockMovements { get; init; }
}
