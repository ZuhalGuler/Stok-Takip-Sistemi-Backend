using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.Dashboard;
using StokTakibi.API.Interfaces;

namespace StokTakibi.API.Controllers;

[Authorize]
[ApiController]
[Route("api/superadmin/dashboard")]
public sealed class SuperAdminDashboardController : ControllerBase
{
    private readonly ISuperAdminDashboardService _service;

    public SuperAdminDashboardController(ISuperAdminDashboardService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<DashboardSummaryDto>>> GetSummary()
        => Ok(new ApiResponse<DashboardSummaryDto> { Success = true, Data = await _service.GetSummaryAsync() });

    [HttpGet("monthly-stock-movements")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<DashboardChartPointDto>>>> GetMonthlyStockMovements()
        => Ok(new ApiResponse<IReadOnlyList<DashboardChartPointDto>> { Success = true, Data = await _service.GetMonthlyStockMovementsAsync() });

    [HttpGet("company-status")]
    public async Task<ActionResult<ApiResponse<CompanyStatusDto>>> GetCompanyStatus()
        => Ok(new ApiResponse<CompanyStatusDto> { Success = true, Data = await _service.GetCompanyStatusAsync() });

    [HttpGet("recent-transactions")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<DashboardRecentTransactionDto>>>> GetRecentTransactions()
        => Ok(new ApiResponse<IReadOnlyList<DashboardRecentTransactionDto>> { Success = true, Data = await _service.GetRecentTransactionsAsync() });

    [HttpGet("daily-stock-movements")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<DashboardChartPointDto>>>> GetDailyStockMovements()
        => Ok(new ApiResponse<IReadOnlyList<DashboardChartPointDto>> { Success = true, Data = await _service.GetDailyStockMovementsAsync() });
}
