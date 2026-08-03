using Microsoft.EntityFrameworkCore;
using StokTakibi.API.Data;
using StokTakibi.API.DTOs.Dashboard;
using StokTakibi.API.Interfaces;

namespace StokTakibi.API.Repositories;

public sealed class SuperAdminDashboardRepository : ISuperAdminDashboardRepository
{
    private readonly ApplicationDbContext _context;

    public SuperAdminDashboardRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardSummaryDto> GetSummaryAsync()
    {
        var today = DateTime.Today;
        var tomorrow = today.AddDays(1);
        var sevenDaysAgo = today.AddDays(-6);

        return new DashboardSummaryDto
        {
            TotalHoldings = await _context.holdings.AsNoTracking().CountAsync(),
            TotalCompanies = await _context.companies.AsNoTracking().CountAsync(),
            ActiveCompanies = await _context.companies.AsNoTracking().CountAsync(x => x.is_active == true),
            PassiveCompanies = await _context.companies.AsNoTracking().CountAsync(x => x.is_active != true),
            TotalUsers = await _context.users.AsNoTracking().CountAsync(),
            ActiveUsers = await _context.users.AsNoTracking().CountAsync(x => x.is_active == true),
            PassiveUsers = await _context.users.AsNoTracking().CountAsync(x => x.is_active != true),
            TotalWarehouses = await _context.warehouses.AsNoTracking().CountAsync(),
            TotalProducts = await _context.products.AsNoTracking().CountAsync(),
            TotalCategories = await _context.categories.AsNoTracking().CountAsync(),
            TotalBrands = await _context.brands.AsNoTracking().CountAsync(),
            TotalSuppliers = await _context.suppliers.AsNoTracking().CountAsync(),
            TotalStockMovements = await _context.stock_movements.AsNoTracking().CountAsync(),
            CriticalStockProducts = await _context.product_stocks
                .AsNoTracking()
                .CountAsync(x => x.critical_stock_level != null && x.quantity <= x.critical_stock_level),
            TodayStockMovements = await _context.stock_movements
                .AsNoTracking()
                .CountAsync(x => x.movement_date >= today && x.movement_date < tomorrow),
            Last7DaysStockMovements = await _context.stock_movements
                .AsNoTracking()
                .CountAsync(x => x.movement_date >= sevenDaysAgo && x.movement_date < tomorrow)
        };
    }

    public async Task<IReadOnlyList<DashboardChartPointDto>> GetMonthlyStockMovementsAsync()
    {
        var firstMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-5);
        var nextMonth = firstMonth.AddMonths(6);
        var grouped = await _context.stock_movements
            .AsNoTracking()
            .Where(x => x.movement_date >= firstMonth && x.movement_date < nextMonth)
            .GroupBy(x => new { x.movement_date!.Value.Year, x.movement_date.Value.Month })
            .Select(g => new { g.Key.Year, g.Key.Month, Count = g.Count() })
            .OrderBy(x => x.Year)
            .ThenBy(x => x.Month)
            .ToListAsync();

        var counts = grouped.ToDictionary(x => (x.Year, x.Month), x => x.Count);
        return Enumerable.Range(0, 6)
            .Select(index =>
            {
                var month = firstMonth.AddMonths(index);
                return new DashboardChartPointDto
                {
                    Label = month.ToString("MMM", new System.Globalization.CultureInfo("tr-TR")),
                    Count = counts.GetValueOrDefault((month.Year, month.Month))
                };
            })
            .ToList();
    }

    public async Task<CompanyStatusDto> GetCompanyStatusAsync()
    {
        var grouped = await _context.companies
            .AsNoTracking()
            .GroupBy(x => x.is_active == true)
            .Select(g => new { IsActive = g.Key, Count = g.Count() })
            .ToListAsync();

        return new CompanyStatusDto
        {
            Active = grouped.Where(x => x.IsActive).Select(x => x.Count).FirstOrDefault(),
            Passive = grouped.Where(x => !x.IsActive).Select(x => x.Count).FirstOrDefault()
        };
    }

    public async Task<IReadOnlyList<DashboardRecentTransactionDto>> GetRecentTransactionsAsync()
    {
        return await _context.stock_movements
            .AsNoTracking()
            .OrderByDescending(x => x.movement_date ?? x.created_at)
            .Take(10)
            .Select(x => new DashboardRecentTransactionDto
            {
                Id = x.id,
                Date = x.movement_date ?? x.created_at,
                User = x.user.first_name + " " + x.user.last_name,
                Action = x.movement_type + " - " + x.product.product_name,
                Status = x.approval_status ?? (x.is_active == true ? "Başarılı" : "Pasif")
            })
            .ToListAsync();
    }

    public async Task<IReadOnlyList<DashboardChartPointDto>> GetDailyStockMovementsAsync()
    {
        var today = DateTime.Today;
        var tomorrow = today.AddDays(1);
        var firstDay = today.AddDays(-6);
        var grouped = await _context.stock_movements
            .AsNoTracking()
            .Where(x => x.movement_date >= firstDay && x.movement_date < tomorrow)
            .GroupBy(x => x.movement_date!.Value.Date)
            .Select(g => new { Date = g.Key, Count = g.Count() })
            .OrderBy(x => x.Date)
            .ToListAsync();

        var counts = grouped.ToDictionary(x => x.Date, x => x.Count);
        return Enumerable.Range(0, 7)
            .Select(index =>
            {
                var day = firstDay.AddDays(index);
                return new DashboardChartPointDto
                {
                    Label = day.ToString("dd MMM", new System.Globalization.CultureInfo("tr-TR")),
                    Count = counts.GetValueOrDefault(day.Date)
                };
            })
            .ToList();
    }
}
