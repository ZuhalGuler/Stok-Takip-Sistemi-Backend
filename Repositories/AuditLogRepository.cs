using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using StokTakibi.API.Data;
using StokTakibi.API.DTOs.AuditLog;
using StokTakibi.API.DTOs.Common;
using StokTakibi.API.Interfaces;
using StokTakibi.API.Models;

namespace StokTakibi.API.Repositories;

public class AuditLogRepository
    : GenericRepository<audit_log>, IAuditLogRepository
{
    private readonly IMapper _mapper;

    public AuditLogRepository(
        ApplicationDbContext context,
        IMapper mapper)
        : base(context)
    {
        _mapper = mapper;
    }

    public async Task<PagedResult<AuditLogDto>> GetAuditLogsAsync(AuditLogQueryDto query)
    {
        IQueryable<audit_log> logs = _context.audit_logs
            .Include(x => x.company)
            .Include(x => x.user)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            logs = logs.Where(x =>
                x.action_type.Contains(query.Search) ||
                x.table_name.Contains(query.Search) ||
                (x.old_data != null && x.old_data.Contains(query.Search)) ||
                (x.new_data != null && x.new_data.Contains(query.Search)));
        }

        if (query.UserId.HasValue)
        {
            logs = logs.Where(x => x.user_id == query.UserId);
        }

        if (query.CompanyId.HasValue)
        {
            logs = logs.Where(x => x.company_id == query.CompanyId);
        }

        if (!string.IsNullOrWhiteSpace(query.Action))
        {
            logs = logs.Where(x => x.action_type == query.Action);
        }

        if (!string.IsNullOrWhiteSpace(query.TableName))
        {
            logs = logs.Where(x => x.table_name == query.TableName);
        }

        if (query.StartDate.HasValue)
        {
            logs = logs.Where(x => x.created_at >= query.StartDate);
        }

        if (query.EndDate.HasValue)
        {
            logs = logs.Where(x => x.created_at <= query.EndDate);
        }

        logs = query.SortBy?.ToLower() switch
        {
            "action" or "action_type" => query.Desc ? logs.OrderByDescending(x => x.action_type) : logs.OrderBy(x => x.action_type),
            "table" or "table_name" => query.Desc ? logs.OrderByDescending(x => x.table_name) : logs.OrderBy(x => x.table_name),
            _ => query.Desc ? logs.OrderByDescending(x => x.created_at) : logs.OrderBy(x => x.created_at)
        };

        var totalCount = await logs.CountAsync();

        var items = await logs
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ProjectTo<AuditLogDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

        return new PagedResult<AuditLogDto>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize
        };
    }

    public async Task<audit_log?> GetByIdWithDetailsAsync(long id)
    {
        return await _context.audit_logs
            .Include(x => x.company)
            .Include(x => x.user)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.id == id);
    }
}
