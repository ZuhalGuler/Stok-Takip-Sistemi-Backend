using StokTakibi.API.DTOs.Product;
using StokTakibi.API.DTOs.ProductStock;

namespace StokTakibi.API.DTOs.Dashboard;

public class DashboardDto
{
    public int TotalHoldings { get; set; }

    public int TotalCompanies { get; set; }

    public int TotalUsers { get; set; }

    public int TotalActiveUsers { get; set; }

    public int TotalPassiveUsers { get; set; }

    public int TotalWarehouses { get; set; }

    public int TotalProducts { get; set; }

    public int TotalCategories { get; set; }

    public int TotalBrands { get; set; }

    public int TotalSuppliers { get; set; }

    public int TotalCustomers { get; set; }

    public int TotalPurchaseOrders { get; set; }

    public int TotalSalesOrders { get; set; }

    public int TotalStockMovements { get; set; }

    public int CriticalStockCount { get; set; }

    public int TodayStockIn { get; set; }

    public int TodayStockOut { get; set; }

    public int TodayMovementCount { get; set; }

    public List<RecentStockMovementDto> RecentStockMovements { get; set; } = new();

    public List<TopProductDto> TopMovedProducts { get; set; } = new();

    public List<TopProductDto> TopSoldProducts { get; set; } = new();

    public List<TopProductDto> TopPurchasedProducts { get; set; } = new();

    public List<WarehouseStockDto> WarehouseStockDistributions { get; set; } = new();

    public List<CategoryProductCountDto> CategoryProductCounts { get; set; } = new();

    public List<MonthlySalesDto> MonthlySalesChart { get; set; } = new();

    public List<MonthlyPurchaseDto> MonthlyPurchaseChart { get; set; } = new();

    public List<ProductDto> RecentProducts { get; set; } = new();

    public List<ProductStockDto> CriticalStockProducts { get; set; } = new();
}