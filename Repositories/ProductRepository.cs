using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using StokTakibi.API.Data;
using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.Product;
using StokTakibi.API.Interfaces;
using StokTakibi.API.Models;

namespace StokTakibi.API.Repositories;

public class ProductRepository : GenericRepository<product>, IProductRepository
{
    private readonly IMapper _mapper;

    public ProductRepository(
        ApplicationDbContext context,
        IMapper mapper)
        : base(context)
    {
        _mapper = mapper;
    }

    public async Task<PagedResult<ProductDto>> GetProductsAsync(ProductQueryDto query)
    {
        IQueryable<product> products = _context.products
            .AsNoTracking()
            .Include(x => x.category)
            .Include(x => x.brand)
            .Include(x => x.product_stocks);

        // Search
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim();

            products = products.Where(x =>
                EF.Functions.Like(x.product_name, $"%{search}%") ||
                EF.Functions.Like(x.product_code, $"%{search}%") ||
                EF.Functions.Like(x.barcode, $"%{search}%"));
        }

        // Company Filter
        if (query.CompanyId.HasValue)
        {
            products = products.Where(x => x.company_id == query.CompanyId.Value);
        }

        // Category Filter
        if (query.CategoryId.HasValue)
        {
            products = products.Where(x => x.category_id == query.CategoryId.Value);
        }

        // Brand Filter
        if (query.BrandId.HasValue)
        {
            products = products.Where(x => x.brand_id == query.BrandId.Value);
        }

        // Active Filter
        if (query.IsActive.HasValue)
        {
            products = products.Where(x => x.is_active == query.IsActive.Value);
        }

        // Sorting
        products = query.SortBy?.Trim().ToLower() switch
        {
            "name" => products.OrderBy(x => x.product_name),

            "price" => products.OrderBy(x => x.sale_price),

            "newest" => products.OrderByDescending(x => x.created_at),

            _ => products.OrderBy(x => x.id)
        };

        var totalCount = await products.CountAsync();

        var items = await products
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ProjectTo<ProductDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

        return new PagedResult<ProductDto>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize
        };
    }
}