using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.Role;
using StokTakibi.API.Models;

namespace StokTakibi.API.Interfaces;

public interface IRoleRepository : IGenericRepository<role>
{
    Task<PagedResult<RoleDto>> GetRolesAsync(RoleQueryDto query);

    Task<role?> GetByIdWithDetailsAsync(int id);

    Task<bool> RoleExistsAsync(string roleCode);

    Task<bool> IsRoleInUseAsync(int roleId);
}