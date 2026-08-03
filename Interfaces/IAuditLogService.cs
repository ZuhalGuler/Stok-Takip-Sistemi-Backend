using StokTakibi.API.DTOs.AuditLog;
using StokTakibi.API.DTOs.Common;

namespace StokTakibi.API.Interfaces;

public interface IAuditLogService
{
    Task<PagedResult<AuditLogDto>> GetAuditLogsAsync(AuditLogQueryDto query);

    Task<AuditLogDto?> GetByIdAsync(long id);
}
