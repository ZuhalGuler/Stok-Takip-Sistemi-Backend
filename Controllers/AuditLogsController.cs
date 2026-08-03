using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StokTakibi.API.DTOs.AuditLog;
using StokTakibi.API.DTOs.Common;
using StokTakibi.API.Interfaces;

namespace StokTakibi.API.Controllers;

[Authorize(Roles = "SuperAdmin,HoldingAdmin,1,2")]
[ApiController]
[Route("api/[controller]")]
public class AuditLogsController : ControllerBase
{
    private readonly IAuditLogService _auditLogService;

    public AuditLogsController(IAuditLogService auditLogService)
    {
        _auditLogService = auditLogService;
    }

    // GET: api/auditlogs
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<AuditLogDto>>>> GetAuditLogs(
        [FromQuery] AuditLogQueryDto query)
    {
        var result = await _auditLogService.GetAuditLogsAsync(query);

        return Ok(new ApiResponse<PagedResult<AuditLogDto>>
        {
            Success = true,
            Message = "Audit log kayıtları başarıyla listelendi.",
            Data = result
        });
    }

    // GET: api/auditlogs/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<AuditLogDto>>> GetAuditLog(long id)
    {
        var log = await _auditLogService.GetByIdAsync(id);

        if (log == null)
        {
            return NotFound(new ApiResponse<AuditLogDto>
            {
                Success = false,
                Message = "Audit log kaydı bulunamadı."
            });
        }

        return Ok(new ApiResponse<AuditLogDto>
        {
            Success = true,
            Message = "Audit log kaydı bulundu.",
            Data = log
        });
    }
}
