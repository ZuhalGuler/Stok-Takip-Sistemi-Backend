using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using StokTakibi.API.Data;
using StokTakibi.API.DTOs.Category;
using StokTakibi.API.DTOs.Common;
using StokTakibi.API.Interfaces;
using StokTakibi.API.Models;

namespace StokTakibi.API.Repositories;

public class CategoryRepository
    : GenericRepository<category>, ICategoryRepository
{
    private readonly IMapper _mapper;

    public CategoryRepository(
        ApplicationDbContext context,
        IMapper mapper)
        : base(context)
    {
        _mapper = mapper;
    }

    public async Task<PagedResult<CategoryDto>> GetCategoriesAsync(CategoryQueryDto query)
    {
        IQueryable<category> categories = _context.categories
            .Include(x => x.company);

        // Search
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            categories = categories.Where(x =>
                x.category_name.Contains(query.Search) ||
                x.category_code.Contains(query.Search));
        }

        // Company Filter
        if (query.CompanyId.HasValue)
        {
            categories = categories.Where(x =>
                x.company_id == query.CompanyId);
        }

        // Active Filter
        if (query.IsActive.HasValue)
        {
            categories = categories.Where(x =>
                x.is_active == query.IsActive);
        }

        // Sorting
        categories = query.SortBy?.ToLower() switch
        {
            "name" => categories.OrderBy(x => x.category_name),

            "newest" => categories.OrderByDescending(x => x.created_at),

            _ => categories.OrderBy(x => x.id)
        };

        var totalCount = await categories.CountAsync();

        var items = await categories
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ProjectTo<CategoryDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

        return new PagedResult<CategoryDto>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize
        };
    }
}