using StokTakibi.API.DTOs.Report;

namespace StokTakibi.API.Interfaces;

public interface IReportService
{
    Task<DashboardReportDto> GetDashboardReportAsync();

    Task<List<StockReportDto>> GetStockReportAsync();

    Task<List<StockReportDto>> GetCriticalStockReportAsync();

    Task<List<WarehouseReportDto>> GetWarehouseReportAsync();

    Task<List<ProductReportDto>> GetProductReportAsync();

    Task<List<CompanyReportDto>> GetCompanyReportAsync();

    Task<List<SupplierReportDto>> GetSupplierReportAsync();
}
