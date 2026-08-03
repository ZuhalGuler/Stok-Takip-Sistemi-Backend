using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using StokTakibi.API.Data;
using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.ProductStock;
using StokTakibi.API.Interfaces;
using StokTakibi.API.Models;

namespace StokTakibi.API.Repositories;

public class ProductStockRepository
    : GenericRepository<product_stock>, IProductStockRepository
{
    private readonly IMapper _mapper;

    public ProductStockRepository(
        ApplicationDbContext context,
        IMapper mapper)
        : base(context)
    {
        _mapper = mapper;
    }

    public async Task<PagedResult<ProductStockDto>> GetProductStocksAsync(ProductStockQueryDto query)
    {
        IQueryable<product_stock> stocks = _context.product_stocks
            .Include(x => x.product)
            .Include(x => x.warehouse)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            stocks = stocks.Where(x =>
                x.product.product_name.Contains(query.Search) ||
                x.product.product_code.Contains(query.Search) ||
                x.warehouse.warehouse_name.Contains(query.Search));
        }

        if (query.WarehouseId.HasValue)
        {
            stocks = stocks.Where(x => x.warehouse_id == query.WarehouseId);
        }

        if (query.ProductId.HasValue)
        {
            stocks = stocks.Where(x => x.product_id == query.ProductId);
        }

        if (query.CriticalStockOnly == true)
        {
            stocks = stocks.Where(x => x.critical_stock_level != null && x.quantity <= x.critical_stock_level);
        }

        stocks = query.SortBy?.ToLower() switch
        {
            "product_name" => query.Desc ? stocks.OrderByDescending(x => x.product.product_name) : stocks.OrderBy(x => x.product.product_name),
            "quantity" => query.Desc ? stocks.OrderByDescending(x => x.quantity) : stocks.OrderBy(x => x.quantity),
            "updated_at" => query.Desc ? stocks.OrderByDescending(x => x.updated_at) : stocks.OrderBy(x => x.updated_at),
            _ => stocks.OrderBy(x => x.id)
        };

        var totalCount = await stocks.CountAsync();

        var items = await stocks
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ProjectTo<ProductStockDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

        return new PagedResult<ProductStockDto>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize
        };
    }

    public async Task<List<product_stock>> GetAllWithDetailsAsync()
    {
        return await _context.product_stocks
            .Include(x => x.product)
            .Include(x => x.warehouse)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<product_stock?> GetByIdWithDetailsAsync(int id)
    {
        return await _context.product_stocks
            .Include(x => x.product)
            .Include(x => x.warehouse)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.id == id);
    }
}