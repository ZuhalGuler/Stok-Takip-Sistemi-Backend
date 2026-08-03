using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using StokTakibi.API.Data;
using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.Role;
using StokTakibi.API.Interfaces;
using StokTakibi.API.Models;

namespace StokTakibi.API.Repositories;

public class RoleRepository
    : GenericRepository<role>, IRoleRepository
{
    private readonly IMapper _mapper;

    public RoleRepository(
        ApplicationDbContext context,
        IMapper mapper)
        : base(context)
    {
        _mapper = mapper;
    }

    public async Task<PagedResult<RoleDto>> GetRolesAsync(RoleQueryDto query)
    {
        IQueryable<role> roles = _context.roles
            .Include(x => x.users)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            roles = roles.Where(x =>
                x.role_name.Contains(query.Search) ||
                x.role_code.Contains(query.Search) ||
                (x.description != null && x.description.Contains(query.Search)));
        }

        if (query.IsActive.HasValue)
        {
            roles = roles.Where(x => x.is_active == query.IsActive);
        }

        roles = query.SortBy?.ToLower() switch
        {
            "code" or "role_code" => query.Desc ? roles.OrderByDescending(x => x.role_code) : roles.OrderBy(x => x.role_code),
            "created_at" => query.Desc ? roles.OrderByDescending(x => x.created_at) : roles.OrderBy(x => x.created_at),
            _ => query.Desc ? roles.OrderByDescending(x => x.role_name) : roles.OrderBy(x => x.role_name)
        };

        var totalCount = await roles.CountAsync();

        var items = await roles
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ProjectTo<RoleDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

        return new PagedResult<RoleDto>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize
        };
    }

    public async Task<role?> GetByIdWithDetailsAsync(int id)
    {
        return await _context.roles
            .Include(x => x.users)
            .Include(x => x.role_permissions)
                .ThenInclude(rp => rp.permission)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.id == id);
    }

    public async Task<bool> RoleExistsAsync(string roleCode)
    {
        return await _context.roles
            .AsNoTracking()
            .AnyAsync(x => x.role_code.ToLower() == roleCode.ToLower());
    }

    public async Task<bool> IsRoleInUseAsync(int roleId)
    {
        return await _context.users
            .AsNoTracking()
            .AnyAsync(x => x.role_id == roleId);
    }
}