using Microsoft.EntityFrameworkCore;
using StokTakibi.API.Data;
using StokTakibi.API.DTOs.Dashboard;
using StokTakibi.API.DTOs.Report;
using StokTakibi.API.Interfaces;

namespace StokTakibi.API.Repositories;

public class ReportRepository : IReportRepository
{
    private readonly ApplicationDbContext _context;

    public ReportRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardReportDto> GetDashboardReportAsync()
    {
        var recentMovements = await _context.stock_movements
            .AsNoTracking()
            .Include(x => x.product)
            .Include(x => x.source_warehouse)
            .Include(x => x.target_warehouse)
            .Include(x => x.user)
            .OrderByDescending(x => x.created_at ?? x.movement_date)
            .Take(10)
            .Select(x => new RecentStockMovementDto
            {
                Id = x.id,
                MovementNo = x.movement_no,
                ProductName = x.product != null ? x.product.product_name : string.Empty,
                SourceWarehouseName = x.source_warehouse != null ? x.source_warehouse.warehouse_name : null,
                TargetWarehouseName = x.target_warehouse != null ? x.target_warehouse.warehouse_name : null,
                UserName = x.user != null ? (x.user.first_name + " " + x.user.last_name) : string.Empty,
                MovementType = x.movement_type,
                Quantity = x.quantity,
                MovementDate = x.movement_date
            })
            .ToListAsync();

        return new DashboardReportDto
        {
            TotalHoldings = await _context.holdings.AsNoTracking().CountAsync(),
            TotalCompanies = await _context.companies.AsNoTracking().CountAsync(),
            TotalUsers = await _context.users.AsNoTracking().CountAsync(),
            TotalProducts = await _context.products.AsNoTracking().CountAsync(),
            TotalWarehouses = await _context.warehouses.AsNoTracking().CountAsync(),
            TotalSuppliers = await _context.suppliers.AsNoTracking().CountAsync(),
            TotalCustomers = await _context.customers.AsNoTracking().CountAsync(),
            CriticalStockCount = await _context.product_stocks
                .AsNoTracking()
                .CountAsync(x => x.critical_stock_level != null && x.quantity <= x.critical_stock_level),
            RecentStockMovements = recentMovements
        };
    }

    public async Task<List<StockReportDto>> GetStockReportAsync()
    {
        return await _context.product_stocks
            .AsNoTracking()
            .Include(x => x.product)
            .Include(x => x.warehouse)
            .Select(x => new StockReportDto
            {
                ProductStockId = x.id,
                ProductId = x.product_id,
                ProductName = x.product != null ? x.product.product_name : string.Empty,
                ProductCode = x.product != null ? x.product.product_code : string.Empty,
                WarehouseId = x.warehouse_id,
                WarehouseName = x.warehouse != null ? x.warehouse.warehouse_name : string.Empty,
                Quantity = x.quantity,
                ReservedQuantity = x.reserved_quantity,
                DamagedQuantity = x.damaged_quantity,
                CriticalStockLevel = x.critical_stock_level,
                IsCritical = x.critical_stock_level != null && x.quantity <= x.critical_stock_level
            })
            .ToListAsync();
    }

    public async Task<List<StockReportDto>> GetCriticalStockReportAsync()
    {
        return await _context.product_stocks
            .AsNoTracking()
            .Include(x => x.product)
            .Include(x => x.warehouse)
            .Where(x => x.critical_stock_level != null && x.quantity <= x.critical_stock_level)
            .Select(x => new StockReportDto
            {
                ProductStockId = x.id,
                ProductId = x.product_id,
                ProductName = x.product != null ? x.product.product_name : string.Empty,
                ProductCode = x.product != null ? x.product.product_code : string.Empty,
                WarehouseId = x.warehouse_id,
                WarehouseName = x.warehouse != null ? x.warehouse.warehouse_name : string.Empty,
                Quantity = x.quantity,
                ReservedQuantity = x.reserved_quantity,
                DamagedQuantity = x.damaged_quantity,
                CriticalStockLevel = x.critical_stock_level,
                IsCritical = true
            })
            .ToListAsync();
    }

    public async Task<List<WarehouseReportDto>> GetWarehouseReportAsync()
    {
        return await _context.warehouses
            .AsNoTracking()
            .Include(x => x.product_stocks)
            .Select(x => new WarehouseReportDto
            {
                WarehouseId = x.id,
                WarehouseName = x.warehouse_name,
                ProductCount = x.product_stocks.Select(ps => ps.product_id).Distinct().Count(),
                TotalStockQuantity = x.product_stocks.Sum(ps => ps.quantity),
                IsActive = x.is_active
            })
            .ToListAsync();
    }

    public async Task<List<ProductReportDto>> GetProductReportAsync()
    {
        return await _context.products
            .AsNoTracking()
            .Include(x => x.category)
            .Include(x => x.brand)
            .Include(x => x.product_stocks)
            .Select(x => new ProductReportDto
            {
                ProductId = x.id,
                ProductName = x.product_name,
                ProductCode = x.product_code,
                CategoryName = x.category != null ? x.category.category_name : null,
                BrandName = x.brand != null ? x.brand.brand_name : null,
                TotalStockQuantity = x.product_stocks.Sum(ps => ps.quantity),
                WarehouseCount = x.product_stocks.Select(ps => ps.warehouse_id).Distinct().Count()
            })
            .ToListAsync();
    }

    public async Task<List<CompanyReportDto>> GetCompanyReportAsync()
    {
        return await _context.companies
            .AsNoTracking()
            .Include(x => x.users)
            .Include(x => x.warehouses)
            .Include(x => x.products)
            .Select(x => new CompanyReportDto
            {
                CompanyId = x.id,
                CompanyName = x.company_name,
                UserCount = x.users.Count,
                WarehouseCount = x.warehouses.Count,
                ProductCount = x.products.Count
            })
            .ToListAsync();
    }

    public async Task<List<SupplierReportDto>> GetSupplierReportAsync()
    {
        return await _context.suppliers
            .AsNoTracking()
            .Include(x => x.company)
            .Include(x => x.purchase_orders)
            .Select(x => new SupplierReportDto
            {
                CompanyId = x.company_id,
                CompanyName = x.company != null ? x.company.company_name : null,
                SupplierId = x.id,
                SupplierName = x.supplier_name,
                OrderCount = x.purchase_orders.Count
            })
            .ToListAsync();
    }
}
