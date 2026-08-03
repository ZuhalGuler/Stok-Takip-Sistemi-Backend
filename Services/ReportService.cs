using StokTakibi.API.DTOs.Report;
using StokTakibi.API.Interfaces;

namespace StokTakibi.API.Services;

public class ReportService : IReportService
{
    private readonly IReportRepository _reportRepository;

    public ReportService(IReportRepository reportRepository)
    {
        _reportRepository = reportRepository;
    }

    public async Task<DashboardReportDto> GetDashboardReportAsync()
    {
        return await _reportRepository.GetDashboardReportAsync();
    }

    public async Task<List<StockReportDto>> GetStockReportAsync()
    {
        return await _reportRepository.GetStockReportAsync();
    }

    public async Task<List<StockReportDto>> GetCriticalStockReportAsync()
    {
        return await _reportRepository.GetCriticalStockReportAsync();
    }

    public async Task<List<WarehouseReportDto>> GetWarehouseReportAsync()
    {
        return await _reportRepository.GetWarehouseReportAsync();
    }

    public async Task<List<ProductReportDto>> GetProductReportAsync()
    {
        return await _reportRepository.GetProductReportAsync();
    }

    public async Task<List<CompanyReportDto>> GetCompanyReportAsync()
    {
        return await _reportRepository.GetCompanyReportAsync();
    }

    public async Task<List<SupplierReportDto>> GetSupplierReportAsync()
    {
        return await _reportRepository.GetSupplierReportAsync();
    }
}
