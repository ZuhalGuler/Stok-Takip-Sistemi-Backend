using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using StokTakibi.API.Data;
using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.Customer;
using StokTakibi.API.Interfaces;
using StokTakibi.API.Models;

namespace StokTakibi.API.Repositories;

public class CustomerRepository
    : GenericRepository<customer>, ICustomerRepository
{
    private readonly IMapper _mapper;

    public CustomerRepository(
        ApplicationDbContext context,
        IMapper mapper)
        : base(context)
    {
        _mapper = mapper;
    }

    public async Task<PagedResult<CustomerDto>> GetCustomersAsync(CustomerQueryDto query)
    {
        IQueryable<customer> customers = _context.customers
            .Include(x => x.company);

        // Search
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            customers = customers.Where(x =>
                (x.customer_name ?? "").Contains(query.Search) ||
                (x.customer_code ?? "").Contains(query.Search) ||
                (x.contact_person ?? "").Contains(query.Search));
        }

        // Company Filter
        if (query.CompanyId.HasValue)
        {
            customers = customers.Where(x =>
                x.company_id == query.CompanyId);
        }

        // Active Filter
        if (query.IsActive.HasValue)
        {
            customers = customers.Where(x =>
                x.is_active == query.IsActive);
        }

        // City Filter
        if (!string.IsNullOrWhiteSpace(query.City))
        {
            customers = customers.Where(x =>
                x.city == query.City);
        }

        // Sorting
        customers = query.SortBy?.ToLower() switch
        {
            "name" => customers.OrderBy(x => x.customer_name),

            "newest" => customers.OrderByDescending(x => x.created_at),

            _ => customers.OrderBy(x => x.id)
        };

        var totalCount = await customers.CountAsync();

        var items = await customers
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ProjectTo<CustomerDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

        return new PagedResult<CustomerDto>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize
        };
    }
}