using AutoMapper;
using StokTakibi.API.DTOs.AuditLog;
using StokTakibi.API.DTOs.Common;
using StokTakibi.API.Interfaces;

namespace StokTakibi.API.Services;

public class AuditLogService : IAuditLogService
{
    private readonly IAuditLogRepository _auditLogRepository;
    private readonly IMapper _mapper;

    public AuditLogService(
        IAuditLogRepository auditLogRepository,
        IMapper mapper)
    {
        _auditLogRepository = auditLogRepository;
        _mapper = mapper;
    }

    public async Task<PagedResult<AuditLogDto>> GetAuditLogsAsync(AuditLogQueryDto query)
    {
        return await _auditLogRepository.GetAuditLogsAsync(query);
    }

    public async Task<AuditLogDto?> GetByIdAsync(long id)
    {
        var log = await _auditLogRepository.GetByIdWithDetailsAsync(id);
        if (log == null)
            return null;

        return _mapper.Map<AuditLogDto>(log);
    }
}
