using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using StokTakibi.API.Data;
using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.StockMovement;
using StokTakibi.API.Interfaces;
using StokTakibi.API.Models;

namespace StokTakibi.API.Repositories;

public class StockMovementRepository
    : GenericRepository<stock_movement>, IStockMovementRepository
{
    private readonly IMapper _mapper;

    public StockMovementRepository(
        ApplicationDbContext context,
        IMapper mapper)
        : base(context)
    {
        _mapper = mapper;
    }

    public async Task<PagedResult<StockMovementDto>> GetStockMovementsAsync(
        StockMovementQueryDto query)
    {
        var movements = _context.stock_movements
            .AsNoTracking()
            .AsQueryable();

        // Search
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.ToLower();

            movements = movements.Where(x =>
                x.movement_no.ToLower().Contains(search) ||
                (x.reference_no != null &&
                 x.reference_no.ToLower().Contains(search)));
        }

        // Product Filter
        if (query.ProductId.HasValue)
        {
            movements = movements.Where(x =>
                x.product_id == query.ProductId);
        }

        // Warehouse Filter
        if (query.WarehouseId.HasValue)
        {
            movements = movements.Where(x =>
                x.source_warehouse_id == query.WarehouseId ||
                x.target_warehouse_id == query.WarehouseId);
        }

        // Movement Type
        if (!string.IsNullOrWhiteSpace(query.MovementType))
        {
            movements = movements.Where(x =>
                x.movement_type == query.MovementType);
        }

        // Date Filter
        if (query.StartDate.HasValue)
        {
            movements = movements.Where(x =>
                x.movement_date >= query.StartDate);
        }

        if (query.EndDate.HasValue)
        {
            movements = movements.Where(x =>
                x.movement_date <= query.EndDate);
        }

        // Sorting
        movements = query.SortBy?.ToLower() switch
        {
            "movement_no" => query.Desc
                ? movements.OrderByDescending(x => x.movement_no)
                : movements.OrderBy(x => x.movement_no),

            "quantity" => query.Desc
                ? movements.OrderByDescending(x => x.quantity)
                : movements.OrderBy(x => x.quantity),

            "movement_type" => query.Desc
                ? movements.OrderByDescending(x => x.movement_type)
                : movements.OrderBy(x => x.movement_type),

            _ => query.Desc
                ? movements.OrderByDescending(x => x.movement_date)
                : movements.OrderBy(x => x.movement_date)
        };

        var totalCount = await movements.CountAsync();

        var items = await movements
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ProjectTo<StockMovementDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

        return new PagedResult<StockMovementDto>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize
        };
    }
}