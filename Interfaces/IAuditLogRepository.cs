using StokTakibi.API.DTOs.AuditLog;
using StokTakibi.API.DTOs.Common;
using StokTakibi.API.Models;

namespace StokTakibi.API.Interfaces;

public interface IAuditLogRepository : IGenericRepository<audit_log>
{
    Task<PagedResult<AuditLogDto>> GetAuditLogsAsync(AuditLogQueryDto query);

    Task<audit_log?> GetByIdWithDetailsAsync(long id);
}
