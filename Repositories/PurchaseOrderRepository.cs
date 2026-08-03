using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using StokTakibi.API.Data;
using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.PurchaseOrder;
using StokTakibi.API.Interfaces;
using StokTakibi.API.Models;

namespace StokTakibi.API.Repositories;

public class PurchaseOrderRepository
    : GenericRepository<purchase_order>, IPurchaseOrderRepository
{
    private readonly IMapper _mapper;

    public PurchaseOrderRepository(
        ApplicationDbContext context,
        IMapper mapper)
        : base(context)
    {
        _mapper = mapper;
    }

    public async Task<PagedResult<PurchaseOrderDto>> GetPurchaseOrdersAsync(PurchaseOrderQueryDto query)
    {
        IQueryable<purchase_order> orders = _context.purchase_orders
            .Include(x => x.company)
            .Include(x => x.supplier)
            .Include(x => x.created_byNavigation)
            .Include(x => x.purchase_order_items)
                .ThenInclude(i => i.product)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            orders = orders.Where(x =>
                x.order_no.Contains(query.Search) ||
                x.supplier.supplier_name.Contains(query.Search) ||
                x.company.company_name.Contains(query.Search));
        }

        if (query.CompanyId.HasValue)
        {
            orders = orders.Where(x => x.company_id == query.CompanyId);
        }

        if (query.SupplierId.HasValue)
        {
            orders = orders.Where(x => x.supplier_id == query.SupplierId);
        }

        if (!string.IsNullOrWhiteSpace(query.Status))
        {
            orders = orders.Where(x => x.status == query.Status);
        }

        if (query.StartDate.HasValue)
        {
            orders = orders.Where(x => x.order_date >= query.StartDate);
        }

        if (query.EndDate.HasValue)
        {
            orders = orders.Where(x => x.order_date <= query.EndDate);
        }

        orders = query.SortBy?.ToLower() switch
        {
            "order_no" => query.Desc ? orders.OrderByDescending(x => x.order_no) : orders.OrderBy(x => x.order_no),
            "total_amount" => query.Desc ? orders.OrderByDescending(x => x.total_amount) : orders.OrderBy(x => x.total_amount),
            "status" => query.Desc ? orders.OrderByDescending(x => x.status) : orders.OrderBy(x => x.status),
            "created_at" => query.Desc ? orders.OrderByDescending(x => x.created_at) : orders.OrderBy(x => x.created_at),
            _ => query.Desc ? orders.OrderByDescending(x => x.order_date) : orders.OrderBy(x => x.order_date)
        };

        var totalCount = await orders.CountAsync();

        var items = await orders
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ProjectTo<PurchaseOrderDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

        return new PagedResult<PurchaseOrderDto>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize
        };
    }

    public async Task<List<purchase_order>> GetAllWithDetailsAsync()
    {
        return await _context.purchase_orders
            .Include(x => x.company)
            .Include(x => x.supplier)
            .Include(x => x.created_byNavigation)
            .Include(x => x.purchase_order_items)
                .ThenInclude(i => i.product)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<purchase_order?> GetByIdWithDetailsAsync(int id)
    {
        return await _context.purchase_orders
            .Include(x => x.company)
            .Include(x => x.supplier)
            .Include(x => x.created_byNavigation)
            .Include(x => x.purchase_order_items)
                .ThenInclude(i => i.product)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.id == id);
    }
}