using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using StokTakibi.API.Data;
using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.Supplier;
using StokTakibi.API.Interfaces;
using StokTakibi.API.Models;

namespace StokTakibi.API.Repositories;

public class SupplierRepository : GenericRepository<supplier>, ISupplierRepository
{
    private readonly IMapper _mapper;

    public SupplierRepository(
        ApplicationDbContext context,
        IMapper mapper)
        : base(context)
    {
        _mapper = mapper;
    }

    public async Task<PagedResult<SupplierDto>> GetSuppliersAsync(SupplierQueryDto query)
    {
        IQueryable<supplier> suppliers = _context.suppliers
            .Include(x => x.company);

        // Search
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            suppliers = suppliers.Where(x =>
                x.supplier_name.Contains(query.Search) ||
                x.supplier_code.Contains(query.Search) ||
                (x.contact_person != null &&
                 x.contact_person.Contains(query.Search))
            );
        }

        // Company Filter
        if (query.CompanyId.HasValue)
        {
            suppliers = suppliers.Where(x =>
                x.company_id == query.CompanyId.Value);
        }

        // Active Filter
        if (query.IsActive.HasValue)
        {
            suppliers = suppliers.Where(x =>
                x.is_active == query.IsActive.Value);
        }

        // City Filter
        if (!string.IsNullOrWhiteSpace(query.City))
        {
            suppliers = suppliers.Where(x =>
                x.city == query.City);
        }

        // Sorting
        suppliers = query.SortBy?.ToLower() switch
        {
            "name" => suppliers.OrderBy(x => x.supplier_name),
            "newest" => suppliers.OrderByDescending(x => x.created_at),
            _ => suppliers.OrderBy(x => x.id)
        };

        var totalCount = await suppliers.CountAsync();

        var items = await suppliers
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ProjectTo<SupplierDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

        return new PagedResult<SupplierDto>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize
        };
    }
}