using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.Permission;

namespace StokTakibi.API.Interfaces;

public interface IPermissionService
    : IGenericService<PermissionDto, CreatePermissionDto, UpdatePermissionDto>
{
    Task<PagedResult<PermissionDto>> GetPermissionsAsync(PermissionQueryDto query);

    Task<List<PermissionDto>> GetRolePermissionsAsync(int roleId);

    Task<bool> AssignPermissionToRoleAsync(int roleId, int permissionId);

    Task<bool> RemovePermissionFromRoleAsync(int roleId, int permissionId);
}
