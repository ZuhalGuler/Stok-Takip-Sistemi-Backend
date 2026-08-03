using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.Permission;
using StokTakibi.API.Interfaces;

namespace StokTakibi.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class PermissionsController : ControllerBase
{
    private readonly IPermissionService _permissionService;

    public PermissionsController(IPermissionService permissionService)
    {
        _permissionService = permissionService;
    }

    // GET: api/permissions
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<PermissionDto>>>> GetPermissions(
        [FromQuery] PermissionQueryDto query)
    {
        var result = await _permissionService.GetPermissionsAsync(query);

        return Ok(new ApiResponse<PagedResult<PermissionDto>>
        {
            Success = true,
            Message = "İzinler başarıyla listelendi.",
            Data = result
        });
    }

    // GET: api/permissions/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<PermissionDto>>> GetPermission(int id)
    {
        var permission = await _permissionService.GetByIdAsync(id);

        if (permission == null)
        {
            return NotFound(new ApiResponse<PermissionDto>
            {
                Success = false,
                Message = "İzin bulunamadı."
            });
        }

        return Ok(new ApiResponse<PermissionDto>
        {
            Success = true,
            Message = "İzin bulundu.",
            Data = permission
        });
    }

    // POST: api/permissions
    [HttpPost]
    [Authorize(Roles = "SuperAdmin,HoldingAdmin,1,2")]
    public async Task<ActionResult<ApiResponse<PermissionDto>>> CreatePermission(
        [FromBody] CreatePermissionDto dto)
    {
        var permission = await _permissionService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetPermission),
            new { id = permission.Id },
            new ApiResponse<PermissionDto>
            {
                Success = true,
                Message = "İzin başarıyla oluşturuldu.",
                Data = permission
            });
    }

    // PUT: api/permissions/5
    [HttpPut("{id}")]
    [Authorize(Roles = "SuperAdmin,HoldingAdmin,1,2")]
    public async Task<ActionResult<ApiResponse<object>>> UpdatePermission(
        int id,
        [FromBody] UpdatePermissionDto dto)
    {
        var updated = await _permissionService.UpdateAsync(id, dto);

        if (!updated)
        {
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "İzin bulunamadı."
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "İzin başarıyla güncellendi."
        });
    }

    // DELETE: api/permissions/5
    [HttpDelete("{id}")]
    [Authorize(Roles = "SuperAdmin,HoldingAdmin,1,2")]
    public async Task<ActionResult<ApiResponse<object>>> DeletePermission(int id)
    {
        var deleted = await _permissionService.DeleteAsync(id);

        if (!deleted)
        {
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "İzin bulunamadı veya bir role atanmış olduğu için silinemiyor."
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "İzin başarıyla silindi."
        });
    }

    // POST: api/permissions/assign
    [HttpPost("assign")]
    [Authorize(Roles = "SuperAdmin,HoldingAdmin,1,2")]
    public async Task<ActionResult<ApiResponse<object>>> AssignPermission(
        [FromBody] AssignPermissionDto dto)
    {
        var assigned = await _permissionService.AssignPermissionToRoleAsync(dto.RoleId, dto.PermissionId);

        if (!assigned)
        {
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "İzin atanamadı. İzin zaten role tanımlı olabilir."
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "İzin role başarıyla atandı."
        });
    }

    // DELETE: api/permissions/remove
    [HttpDelete("remove")]
    [Authorize(Roles = "SuperAdmin,HoldingAdmin,1,2")]
    public async Task<ActionResult<ApiResponse<object>>> RemovePermission(
        [FromQuery] int roleId,
        [FromQuery] int permissionId)
    {
        var removed = await _permissionService.RemovePermissionFromRoleAsync(roleId, permissionId);

        if (!removed)
        {
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Rol yetkisi bulunamadı."
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "İzin rolden başarıyla kaldırıldı."
        });
    }

    // GET: api/permissions/role/5
    [HttpGet("role/{roleId}")]
    public async Task<ActionResult<ApiResponse<List<PermissionDto>>>> GetRolePermissions(int roleId)
    {
        var permissions = await _permissionService.GetRolePermissionsAsync(roleId);

        return Ok(new ApiResponse<List<PermissionDto>>
        {
            Success = true,
            Message = "Rol izinleri başarıyla listelendi.",
            Data = permissions
        });
    }
}
