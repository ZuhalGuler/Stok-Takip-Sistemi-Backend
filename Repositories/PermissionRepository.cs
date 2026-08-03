using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using StokTakibi.API.Data;
using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.Permission;
using StokTakibi.API.Interfaces;
using StokTakibi.API.Models;

namespace StokTakibi.API.Repositories;

public class PermissionRepository
    : GenericRepository<permission>, IPermissionRepository
{
    private readonly IMapper _mapper;

    public PermissionRepository(
        ApplicationDbContext context,
        IMapper mapper)
        : base(context)
    {
        _mapper = mapper;
    }

    public async Task<PagedResult<PermissionDto>> GetPermissionsAsync(PermissionQueryDto query)
    {
        IQueryable<permission> permissions = _context.permissions.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            permissions = permissions.Where(x =>
                x.permission_name.Contains(query.Search) ||
                x.permission_code.Contains(query.Search) ||
                x.module_name.Contains(query.Search) ||
                (x.description != null && x.description.Contains(query.Search)));
        }

        if (!string.IsNullOrWhiteSpace(query.ModuleName))
        {
            permissions = permissions.Where(x => x.module_name == query.ModuleName);
        }

        if (query.IsActive.HasValue)
        {
            permissions = permissions.Where(x => x.is_active == query.IsActive);
        }

        permissions = query.SortBy?.ToLower() switch
        {
            "code" or "permission_code" => query.Desc ? permissions.OrderByDescending(x => x.permission_code) : permissions.OrderBy(x => x.permission_code),
            "module" or "module_name" => query.Desc ? permissions.OrderByDescending(x => x.module_name) : permissions.OrderBy(x => x.module_name),
            "created_at" => query.Desc ? permissions.OrderByDescending(x => x.created_at) : permissions.OrderBy(x => x.created_at),
            _ => query.Desc ? permissions.OrderByDescending(x => x.permission_name) : permissions.OrderBy(x => x.permission_name)
        };

        var totalCount = await permissions.CountAsync();

        var items = await permissions
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ProjectTo<PermissionDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

        return new PagedResult<PermissionDto>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize
        };
    }

    public async Task<List<PermissionDto>> GetRolePermissionsAsync(int roleId)
    {
        return await _context.role_permissions
            .AsNoTracking()
            .Where(rp => rp.role_id == roleId)
            .Select(rp => rp.permission)
            .ProjectTo<PermissionDto>(_mapper.ConfigurationProvider)
            .ToListAsync();
    }

    public async Task<bool> AssignPermissionToRoleAsync(int roleId, int permissionId)
    {
        var exists = await IsPermissionAssignedToRoleAsync(roleId, permissionId);
        if (exists)
            return false;

        var rolePermission = new role_permission
        {
            role_id = roleId,
            permission_id = permissionId,
            created_at = DateTime.Now
        };

        await _context.role_permissions.AddAsync(rolePermission);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RemovePermissionFromRoleAsync(int roleId, int permissionId)
    {
        var entity = await _context.role_permissions
            .FirstOrDefaultAsync(rp => rp.role_id == roleId && rp.permission_id == permissionId);

        if (entity == null)
            return false;

        _context.role_permissions.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> IsPermissionAssignedToRoleAsync(int roleId, int permissionId)
    {
        return await _context.role_permissions
            .AsNoTracking()
            .AnyAsync(rp => rp.role_id == roleId && rp.permission_id == permissionId);
    }

    public async Task<bool> IsPermissionInUseAsync(int permissionId)
    {
        return await _context.role_permissions
            .AsNoTracking()
            .AnyAsync(rp => rp.permission_id == permissionId);
    }
}
