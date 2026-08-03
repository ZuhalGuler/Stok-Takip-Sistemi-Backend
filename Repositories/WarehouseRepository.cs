using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using StokTakibi.API.Data;
using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.Warehouse;
using StokTakibi.API.Interfaces;
using StokTakibi.API.Models;

namespace StokTakibi.API.Repositories;

public class WarehouseRepository
    : GenericRepository<warehouse>, IWarehouseRepository
{
    private readonly IMapper _mapper;

    public WarehouseRepository(
        ApplicationDbContext context,
        IMapper mapper)
        : base(context)
    {
        _mapper = mapper;
    }

    public async Task<PagedResult<WarehouseDto>> GetWarehousesAsync(WarehouseQueryDto query)
    {
        IQueryable<warehouse> warehouses = _context.warehouses
            .Include(x => x.company)
            .Include(x => x.manager);

        // Search
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            warehouses = warehouses.Where(x =>
                (x.warehouse_name != null && x.warehouse_name.Contains(query.Search)) ||
                (x.warehouse_code != null && x.warehouse_code.Contains(query.Search)));
        }

        // Company Filter
        if (query.CompanyId.HasValue)
        {
            warehouses = warehouses.Where(x =>
                x.company_id == query.CompanyId.Value);
        }

        // Warehouse Type Filter
        if (!string.IsNullOrWhiteSpace(query.WarehouseType))
        {
            warehouses = warehouses.Where(x =>
                x.warehouse_type != null &&
                x.warehouse_type == query.WarehouseType);
        }

        // Active Filter
        if (query.IsActive.HasValue)
        {
            warehouses = warehouses.Where(x =>
                x.is_active == query.IsActive.Value);
        }

        // Sorting
        warehouses = query.SortBy?.ToLower() switch
        {
            "name" => warehouses.OrderBy(x => x.warehouse_name),

            "code" => warehouses.OrderBy(x => x.warehouse_code),

            "type" => warehouses.OrderBy(x => x.warehouse_type),

            "newest" => warehouses.OrderByDescending(x => x.created_at),

            _ => warehouses.OrderBy(x => x.id)
        };

        var totalCount = await warehouses.CountAsync();

        var items = await warehouses
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ProjectTo<WarehouseDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

        return new PagedResult<WarehouseDto>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize
        };
    }
}