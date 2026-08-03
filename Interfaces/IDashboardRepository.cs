using StokTakibi.API.DTOs.Dashboard;

namespace StokTakibi.API.Interfaces;

public interface IDashboardRepository
{
    Task<DashboardDto> GetDashboardAsync();
}