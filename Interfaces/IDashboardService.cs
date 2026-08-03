using StokTakibi.API.DTOs.Dashboard;

namespace StokTakibi.API.Interfaces;

public interface IDashboardService
{
    Task<DashboardDto> GetDashboardDataAsync();
}
