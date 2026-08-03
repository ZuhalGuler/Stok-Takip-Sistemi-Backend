using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.Permission;
using StokTakibi.API.Models;

namespace StokTakibi.API.Interfaces;

public interface IPermissionRepository : IGenericRepository<permission>
{
    Task<PagedResult<PermissionDto>> GetPermissionsAsync(PermissionQueryDto query);

    Task<List<PermissionDto>> GetRolePermissionsAsync(int roleId);

    Task<bool> AssignPermissionToRoleAsync(int roleId, int permissionId);

    Task<bool> RemovePermissionFromRoleAsync(int roleId, int permissionId);

    Task<bool> IsPermissionAssignedToRoleAsync(int roleId, int permissionId);

    Task<bool> IsPermissionInUseAsync(int permissionId);
}
