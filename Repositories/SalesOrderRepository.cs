using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using StokTakibi.API.Data;
using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.SalesOrder;
using StokTakibi.API.Interfaces;
using StokTakibi.API.Models;

namespace StokTakibi.API.Repositories;

public class SalesOrderRepository
    : GenericRepository<sales_order>, ISalesOrderRepository
{
    private readonly IMapper _mapper;

    public SalesOrderRepository(
        ApplicationDbContext context,
        IMapper mapper)
        : base(context)
    {
        _mapper = mapper;
    }

    public async Task<PagedResult<SalesOrderDto>> GetSalesOrdersAsync(SalesOrderQueryDto query)
    {
        IQueryable<sales_order> orders = _context.sales_orders
            .Include(x => x.company)
            .Include(x => x.customer)
            .Include(x => x.created_byNavigation)
            .Include(x => x.sales_order_items)
                .ThenInclude(i => i.product)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            orders = orders.Where(x =>
                (x.order_no != null && x.order_no.Contains(query.Search)) ||
                x.customer.customer_name.Contains(query.Search) ||
                x.company.company_name.Contains(query.Search));
        }

        if (query.CompanyId.HasValue)
        {
            orders = orders.Where(x => x.company_id == query.CompanyId);
        }

        if (query.CustomerId.HasValue)
        {
            orders = orders.Where(x => x.customer_id == query.CustomerId);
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
            "orderno" or "order_no" => query.Desc ? orders.OrderByDescending(x => x.order_no) : orders.OrderBy(x => x.order_no),
            "customer" => query.Desc ? orders.OrderByDescending(x => x.customer.customer_name) : orders.OrderBy(x => x.customer.customer_name),
            "totalamount" or "total_amount" => query.Desc ? orders.OrderByDescending(x => x.total_amount) : orders.OrderBy(x => x.total_amount),
            "status" => query.Desc ? orders.OrderByDescending(x => x.status) : orders.OrderBy(x => x.status),
            _ => query.Desc ? orders.OrderByDescending(x => x.order_date) : orders.OrderBy(x => x.order_date)
        };

        var totalCount = await orders.CountAsync();

        var items = await orders
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ProjectTo<SalesOrderDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

        return new PagedResult<SalesOrderDto>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize
        };
    }

    public async Task<List<sales_order>> GetAllWithDetailsAsync()
    {
        return await _context.sales_orders
            .Include(x => x.company)
            .Include(x => x.customer)
            .Include(x => x.created_byNavigation)
            .Include(x => x.sales_order_items)
                .ThenInclude(i => i.product)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<sales_order?> GetByIdWithDetailsAsync(int id)
    {
        return await _context.sales_orders
            .Include(x => x.company)
            .Include(x => x.customer)
            .Include(x => x.created_byNavigation)
            .Include(x => x.sales_order_items)
                .ThenInclude(i => i.product)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.id == id);
    }
}