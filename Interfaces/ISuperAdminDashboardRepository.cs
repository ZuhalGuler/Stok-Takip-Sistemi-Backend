using StokTakibi.API.DTOs.Dashboard;

namespace StokTakibi.API.Interfaces;

public interface ISuperAdminDashboardRepository
{
    Task<DashboardSummaryDto> GetSummaryAsync();
    Task<IReadOnlyList<DashboardChartPointDto>> GetMonthlyStockMovementsAsync();
    Task<CompanyStatusDto> GetCompanyStatusAsync();
    Task<IReadOnlyList<DashboardRecentTransactionDto>> GetRecentTransactionsAsync();
    Task<IReadOnlyList<DashboardChartPointDto>> GetDailyStockMovementsAsync();
}
