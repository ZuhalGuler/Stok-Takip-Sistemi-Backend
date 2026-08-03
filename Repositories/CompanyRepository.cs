using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using StokTakibi.API.Data;
using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.Company;
using StokTakibi.API.Interfaces;
using StokTakibi.API.Models;

namespace StokTakibi.API.Repositories;

public class CompanyRepository
    : GenericRepository<company>, ICompanyRepository
{
    private readonly IMapper _mapper;

    public CompanyRepository(
        ApplicationDbContext context,
        IMapper mapper)
        : base(context)
    {
        _mapper = mapper;
    }

    public async Task<PagedResult<CompanyDto>> GetCompaniesAsync(CompanyQueryDto query)
    {
        IQueryable<company> companies = _context.companies;

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            companies = companies.Where(x =>
                x.company_name.Contains(query.Search) ||
                x.company_code.Contains(query.Search));
        }

        if (query.HoldingId.HasValue)
        {
            companies = companies.Where(x =>
                x.holding_id == query.HoldingId);
        }

        if (query.IsActive.HasValue)
        {
            companies = companies.Where(x =>
                x.is_active == query.IsActive);
        }

        if (!string.IsNullOrWhiteSpace(query.City))
        {
            companies = companies.Where(x =>
                x.city == query.City);
        }

        companies = query.SortBy?.ToLower() switch
        {
            "name" => companies.OrderBy(x => x.company_name),
            "newest" => companies.OrderByDescending(x => x.created_at),
            _ => companies.OrderBy(x => x.id)
        };

        var totalCount = await companies.CountAsync();

        var items = await companies
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ProjectTo<CompanyDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

        return new PagedResult<CompanyDto>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize
        };
    }
}