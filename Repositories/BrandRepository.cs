using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using StokTakibi.API.Data;
using StokTakibi.API.DTOs.Brand;
using StokTakibi.API.DTOs.Common;
using StokTakibi.API.Interfaces;
using StokTakibi.API.Models;

namespace StokTakibi.API.Repositories;

public class BrandRepository
    : GenericRepository<brand>, IBrandRepository
{
    private readonly IMapper _mapper;

    public BrandRepository(
        ApplicationDbContext context,
        IMapper mapper)
        : base(context)
    {
        _mapper = mapper;
    }

    public async Task<PagedResult<BrandDto>> GetBrandsAsync(BrandQueryDto query)
    {
        IQueryable<brand> brands = _context.brands;

        // Search
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            brands = brands.Where(x =>
                x.brand_name.Contains(query.Search) ||
                x.brand_code.Contains(query.Search));
        }

        // Company Filter
        if (query.CompanyId.HasValue)
        {
            brands = brands.Where(x =>
                x.company_id == query.CompanyId);
        }

        // Active Filter
        if (query.IsActive.HasValue)
        {
            brands = brands.Where(x =>
                x.is_active == query.IsActive);
        }

        // Sorting
        brands = query.SortBy?.ToLower() switch
        {
            "name" => brands.OrderBy(x => x.brand_name),

            "newest" => brands.OrderByDescending(x => x.created_at),

            _ => brands.OrderBy(x => x.id)
        };

        var totalCount = await brands.CountAsync();

        var items = await brands
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ProjectTo<BrandDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

        return new PagedResult<BrandDto>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize
        };
    }
}