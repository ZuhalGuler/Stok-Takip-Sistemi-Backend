using AutoMapper;
using Microsoft.EntityFrameworkCore;
using StokTakibi.API.Data;
using StokTakibi.API.DTOs.Dashboard;
using StokTakibi.API.DTOs.Product;
using StokTakibi.API.DTOs.ProductStock;
using StokTakibi.API.Interfaces;

namespace StokTakibi.API.Repositories;
public class DashboardRepository : IDashboardRepository
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;

    public DashboardRepository(
        ApplicationDbContext context,
        IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<DashboardDto> GetDashboardAsync()
    {
        var today = DateTime.Today;
        var startOfYear = new DateOnly(today.Year, 1, 1);

        var dto = new DashboardDto
        {
            TotalHoldings = await _context.holdings.AsNoTracking().CountAsync(),
            TotalCompanies = await _context.companies.AsNoTracking().CountAsync(),
            TotalUsers = await _context.users.AsNoTracking().CountAsync(),
            TotalActiveUsers = await _context.users.AsNoTracking().CountAsync(x => x.is_active == true),
            TotalPassiveUsers = await _context.users.AsNoTracking().CountAsync(x => x.is_active != true),
            TotalWarehouses = await _context.warehouses.AsNoTracking().CountAsync(),
            TotalProducts = await _context.products.AsNoTracking().CountAsync(),
            TotalCategories = await _context.categories.AsNoTracking().CountAsync(),
            TotalBrands = await _context.brands.AsNoTracking().CountAsync(),
            TotalSuppliers = await _context.suppliers.AsNoTracking().CountAsync(),
            TotalCustomers = await _context.customers.AsNoTracking().CountAsync(),
            TotalPurchaseOrders = await _context.purchase_orders.AsNoTracking().CountAsync(),
            TotalSalesOrders = await _context.sales_orders.AsNoTracking().CountAsync(),
            TotalStockMovements = await _context.stock_movements.AsNoTracking().CountAsync(),

            CriticalStockCount = await _context.product_stocks
                .AsNoTracking()
                .CountAsync(x => x.critical_stock_level != null && x.quantity <= x.critical_stock_level),

            TodayStockIn = await _context.stock_movements
                .AsNoTracking()
                .Where(x => x.movement_type == "Giriş" && x.movement_date != null && x.movement_date.Value.Date == today)
                .SumAsync(x => (int?)x.quantity) ?? 0,

            TodayStockOut = await _context.stock_movements
                .AsNoTracking()
                .Where(x => x.movement_type == "Çıkış" && x.movement_date != null && x.movement_date.Value.Date == today)
                .SumAsync(x => (int?)x.quantity) ?? 0,

            TodayMovementCount = await _context.stock_movements
                .AsNoTracking()
                .CountAsync(x => x.movement_date != null && x.movement_date.Value.Date == today),

            RecentStockMovements = await _context.stock_movements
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
                .ToListAsync(),

            TopMovedProducts = await _context.stock_movements
                .AsNoTracking()
                .GroupBy(x => new { x.product_id, x.product.product_name, x.product.product_code })
                .Select(g => new TopProductDto
                {
                    ProductId = g.Key.product_id,
                    ProductName = g.Key.product_name,
                    ProductCode = g.Key.product_code,
                    TotalQuantity = g.Sum(x => x.quantity),
                    TotalAmount = g.Sum(x => x.total_price)
                })
                .OrderByDescending(x => x.TotalQuantity)
                .Take(5)
                .ToListAsync(),

            TopSoldProducts = await _context.sales_order_items
                .AsNoTracking()
                .GroupBy(x => new { x.product_id, x.product.product_name, x.product.product_code })
                .Select(g => new TopProductDto
                {
                    ProductId = g.Key.product_id,
                    ProductName = g.Key.product_name,
                    ProductCode = g.Key.product_code,
                    TotalQuantity = g.Sum(x => x.quantity),
                    TotalAmount = g.Sum(x => x.total_price)
                })
                .OrderByDescending(x => x.TotalQuantity)
                .Take(5)
                .ToListAsync(),

            TopPurchasedProducts = await _context.purchase_order_items
                .AsNoTracking()
                .GroupBy(x => new { x.product_id, x.product.product_name, x.product.product_code })
                .Select(g => new TopProductDto
                {
                    ProductId = g.Key.product_id,
                    ProductName = g.Key.product_name,
                    ProductCode = g.Key.product_code,
                    TotalQuantity = g.Sum(x => x.quantity),
                    TotalAmount = g.Sum(x => x.total_price)
                })
                .OrderByDescending(x => x.TotalQuantity)
                .Take(5)
                .ToListAsync(),

            WarehouseStockDistributions = await _context.product_stocks
                .AsNoTracking()
                .GroupBy(x => new { x.warehouse_id, x.warehouse.warehouse_name })
                .Select(g => new WarehouseStockDto
                {
                    WarehouseId = g.Key.warehouse_id,
                    WarehouseName = g.Key.warehouse_name,
                    TotalStockQuantity = g.Sum(x => x.quantity),
                    ProductCount = g.Select(x => x.product_id).Distinct().Count()
                })
                .ToListAsync(),

            CategoryProductCounts = await _context.products
                .AsNoTracking()
                .GroupBy(x => new { x.category_id, x.category.category_name })
                .Select(g => new CategoryProductCountDto
                {
                    CategoryId = g.Key.category_id,
                    CategoryName = g.Key.category_name,
                    ProductCount = g.Count()
                })
                .ToListAsync(),

            MonthlySalesChart = await _context.sales_orders
                .AsNoTracking()
                .Where(x => x.order_date != null && x.order_date >= startOfYear)
                .GroupBy(x => new { x.order_date!.Value.Year, x.order_date!.Value.Month })
                .Select(g => new MonthlySalesDto
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    MonthName = g.Key.Month.ToString(),
                    OrderCount = g.Count(),
                    TotalAmount = g.Sum(x => x.total_amount ?? 0)
                })
                .OrderBy(x => x.Year).ThenBy(x => x.Month)
                .ToListAsync(),

            MonthlyPurchaseChart = await _context.purchase_orders
                .AsNoTracking()
                .Where(x => x.order_date != null && x.order_date >= startOfYear)
                .GroupBy(x => new { x.order_date!.Value.Year, x.order_date!.Value.Month })
                .Select(g => new MonthlyPurchaseDto
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    MonthName = g.Key.Month.ToString(),
                    OrderCount = g.Count(),
                    TotalAmount = g.Sum(x => x.total_amount ?? 0)
                })
                .OrderBy(x => x.Year).ThenBy(x => x.Month)
                .ToListAsync(),

            RecentProducts = _mapper.Map<List<ProductDto>>(
                await _context.products
                    .AsNoTracking()
                    .Include(x => x.category)
                    .Include(x => x.brand)
                    .OrderByDescending(x => x.created_at)
                    .Take(5)
                    .ToListAsync()
            ),

            CriticalStockProducts = _mapper.Map<List<ProductStockDto>>(
                await _context.product_stocks
                    .AsNoTracking()
                    .Include(x => x.product)
                    .Include(x => x.warehouse)
                    .Where(x => x.critical_stock_level != null && x.quantity <= x.critical_stock_level)
                    .Take(10)
                    .ToListAsync()
            )
        };

        return dto;
    }
}