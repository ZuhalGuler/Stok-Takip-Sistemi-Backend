using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.Report;
using StokTakibi.API.Interfaces;

namespace StokTakibi.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService)
    {
        _reportService = reportService;
    }

    // GET: api/reports/dashboard
    [HttpGet("dashboard")]
    public async Task<ActionResult<ApiResponse<DashboardReportDto>>> GetDashboardReport()
    {
        var data = await _reportService.GetDashboardReportAsync();

        return Ok(new ApiResponse<DashboardReportDto>
        {
            Success = true,
            Message = "Dashboard raporu başarıyla alıntılandı.",
            Data = data
        });
    }

    // GET: api/reports/stocks
    [HttpGet("stocks")]
    public async Task<ActionResult<ApiResponse<List<StockReportDto>>>> GetStockReport()
    {
        var data = await _reportService.GetStockReportAsync();

        return Ok(new ApiResponse<List<StockReportDto>>
        {
            Success = true,
            Message = "Stok raporu başarıyla alıntılandı.",
            Data = data
        });
    }

    // GET: api/reports/critical-stocks
    [HttpGet("critical-stocks")]
    public async Task<ActionResult<ApiResponse<List<StockReportDto>>>> GetCriticalStockReport()
    {
        var data = await _reportService.GetCriticalStockReportAsync();

        return Ok(new ApiResponse<List<StockReportDto>>
        {
            Success = true,
            Message = "Kritik stok raporu başarıyla alıntılandı.",
            Data = data
        });
    }

    // GET: api/reports/warehouses
    [HttpGet("warehouses")]
    public async Task<ActionResult<ApiResponse<List<WarehouseReportDto>>>> GetWarehouseReport()
    {
        var data = await _reportService.GetWarehouseReportAsync();

        return Ok(new ApiResponse<List<WarehouseReportDto>>
        {
            Success = true,
            Message = "Depo raporu başarıyla alıntılandı.",
            Data = data
        });
    }

    // GET: api/reports/products
    [HttpGet("products")]
    public async Task<ActionResult<ApiResponse<List<ProductReportDto>>>> GetProductReport()
    {
        var data = await _reportService.GetProductReportAsync();

        return Ok(new ApiResponse<List<ProductReportDto>>
        {
            Success = true,
            Message = "Ürün raporu başarıyla alıntılandı.",
            Data = data
        });
    }

    // GET: api/reports/companies
    [HttpGet("companies")]
    public async Task<ActionResult<ApiResponse<List<CompanyReportDto>>>> GetCompanyReport()
    {
        var data = await _reportService.GetCompanyReportAsync();

        return Ok(new ApiResponse<List<CompanyReportDto>>
        {
            Success = true,
            Message = "Firma raporu başarıyla alıntılandı.",
            Data = data
        });
    }

    // GET: api/reports/suppliers
    [HttpGet("suppliers")]
    public async Task<ActionResult<ApiResponse<List<SupplierReportDto>>>> GetSupplierReport()
    {
        var data = await _reportService.GetSupplierReportAsync();

        return Ok(new ApiResponse<List<SupplierReportDto>>
        {
            Success = true,
            Message = "Tedarikçi raporu başarıyla alıntılandı.",
            Data = data
        });
    }
}
