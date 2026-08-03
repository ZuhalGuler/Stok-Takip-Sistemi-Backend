using StokTakibi.API.DTOs.Dashboard;
using StokTakibi.API.Interfaces;

namespace StokTakibi.API.Services;

public sealed class SuperAdminDashboardService : ISuperAdminDashboardService
{
    private readonly ISuperAdminDashboardRepository _repository;

    public SuperAdminDashboardService(ISuperAdminDashboardRepository repository)
    {
        _repository = repository;
    }

    public Task<DashboardSummaryDto> GetSummaryAsync() => _repository.GetSummaryAsync();
    public Task<IReadOnlyList<DashboardChartPointDto>> GetMonthlyStockMovementsAsync() => _repository.GetMonthlyStockMovementsAsync();
    public Task<CompanyStatusDto> GetCompanyStatusAsync() => _repository.GetCompanyStatusAsync();
    public Task<IReadOnlyList<DashboardRecentTransactionDto>> GetRecentTransactionsAsync() => _repository.GetRecentTransactionsAsync();
    public Task<IReadOnlyList<DashboardChartPointDto>> GetDailyStockMovementsAsync() => _repository.GetDailyStockMovementsAsync();
}
