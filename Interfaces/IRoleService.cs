using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.Role;

namespace StokTakibi.API.Interfaces;

public interface IRoleService
    : IGenericService<RoleDto, CreateRoleDto, UpdateRoleDto>
{
    Task<PagedResult<RoleDto>> GetRolesAsync(RoleQueryDto query);

    Task<bool> RoleExistsAsync(string roleCode);
}
