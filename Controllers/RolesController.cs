using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.Role;
using StokTakibi.API.Interfaces;

namespace StokTakibi.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class RolesController : ControllerBase
{
    private readonly IRoleService _roleService;

    public RolesController(IRoleService roleService)
    {
        _roleService = roleService;
    }

    // GET: api/roles
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<RoleDto>>>> GetRoles(
        [FromQuery] RoleQueryDto query)
    {
        var result = await _roleService.GetRolesAsync(query);

        return Ok(new ApiResponse<PagedResult<RoleDto>>
        {
            Success = true,
            Message = "Roller başarıyla listelendi.",
            Data = result
        });
    }

    // GET: api/roles/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<RoleDto>>> GetRole(int id)
    {
        var role = await _roleService.GetByIdAsync(id);

        if (role == null)
        {
            return NotFound(new ApiResponse<RoleDto>
            {
                Success = false,
                Message = "Rol bulunamadı."
            });
        }

        return Ok(new ApiResponse<RoleDto>
        {
            Success = true,
            Message = "Rol bulundu.",
            Data = role
        });
    }

    // POST: api/roles
    [HttpPost]
    [Authorize(Roles = "SuperAdmin,HoldingAdmin,1,2")]
    public async Task<ActionResult<ApiResponse<RoleDto>>> CreateRole(
        [FromBody] CreateRoleDto dto)
    {
        try
        {
            var role = await _roleService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetRole),
                new { id = role.Id },
                new ApiResponse<RoleDto>
                {
                    Success = true,
                    Message = "Rol başarıyla oluşturuldu.",
                    Data = role
                });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new ApiResponse<RoleDto>
            {
                Success = false,
                Message = ex.Message
            });
        }
    }

    // PUT: api/roles/5
    [HttpPut("{id}")]
    [Authorize(Roles = "SuperAdmin,HoldingAdmin,1,2")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateRole(
        int id,
        [FromBody] UpdateRoleDto dto)
    {
        var updated = await _roleService.UpdateAsync(id, dto);

        if (!updated)
        {
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Rol bulunamadı."
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Rol başarıyla güncellendi."
        });
    }

    // DELETE: api/roles/5
    [HttpDelete("{id}")]
    [Authorize(Roles = "SuperAdmin,HoldingAdmin,1,2")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteRole(int id)
    {
        var deleted = await _roleService.DeleteAsync(id);

        if (!deleted)
        {
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Rol bulunamadı veya bir kullanıcıya atanmış olduğu için silinemiyor."
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Rol başarıyla silindi."
        });
    }
}