using AutoMapper;
using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.Role;
using StokTakibi.API.Interfaces;
using StokTakibi.API.Models;

namespace StokTakibi.API.Services;

public class RoleService
    : GenericService<role, RoleDto, CreateRoleDto, UpdateRoleDto>,
      IRoleService
{
    private readonly IRoleRepository _roleRepository;

    public RoleService(
        IRoleRepository roleRepository,
        IMapper mapper)
        : base(roleRepository, mapper)
    {
        _roleRepository = roleRepository;
    }

    public async Task<PagedResult<RoleDto>> GetRolesAsync(RoleQueryDto query)
    {
        return await _roleRepository.GetRolesAsync(query);
    }

    public async Task<bool> RoleExistsAsync(string roleCode)
    {
        return await _roleRepository.RoleExistsAsync(roleCode);
    }

    public override async Task<RoleDto> CreateAsync(CreateRoleDto dto)
    {
        var exists = await _roleRepository.RoleExistsAsync(dto.RoleCode);
        if (exists)
        {
            throw new InvalidOperationException($"'{dto.RoleCode}' kodlu rol zaten mevcut.");
        }

        return await base.CreateAsync(dto);
    }

    public override async Task<bool> DeleteAsync(int id)
    {
        var isUsed = await _roleRepository.IsRoleInUseAsync(id);
        if (isUsed)
        {
            return false;
        }

        return await base.DeleteAsync(id);
    }
}
