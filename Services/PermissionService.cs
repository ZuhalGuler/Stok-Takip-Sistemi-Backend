using AutoMapper;
using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.Permission;
using StokTakibi.API.Interfaces;
using StokTakibi.API.Models;

namespace StokTakibi.API.Services;

public class PermissionService
    : GenericService<permission, PermissionDto, CreatePermissionDto, UpdatePermissionDto>,
      IPermissionService
{
    private readonly IPermissionRepository _permissionRepository;

    public PermissionService(
        IPermissionRepository permissionRepository,
        IMapper mapper)
        : base(permissionRepository, mapper)
    {
        _permissionRepository = permissionRepository;
    }

    public async Task<PagedResult<PermissionDto>> GetPermissionsAsync(PermissionQueryDto query)
    {
        return await _permissionRepository.GetPermissionsAsync(query);
    }

    public async Task<List<PermissionDto>> GetRolePermissionsAsync(int roleId)
    {
        return await _permissionRepository.GetRolePermissionsAsync(roleId);
    }

    public async Task<bool> AssignPermissionToRoleAsync(int roleId, int permissionId)
    {
        var alreadyAssigned = await _permissionRepository.IsPermissionAssignedToRoleAsync(roleId, permissionId);
        if (alreadyAssigned)
        {
            return false;
        }

        return await _permissionRepository.AssignPermissionToRoleAsync(roleId, permissionId);
    }

    public async Task<bool> RemovePermissionFromRoleAsync(int roleId, int permissionId)
    {
        return await _permissionRepository.RemovePermissionFromRoleAsync(roleId, permissionId);
    }

    public override async Task<bool> DeleteAsync(int id)
    {
        var inUse = await _permissionRepository.IsPermissionInUseAsync(id);
        if (inUse)
        {
            return false;
        }

        return await base.DeleteAsync(id);
    }
}
