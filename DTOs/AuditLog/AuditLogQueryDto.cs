using StokTakibi.API.DTOs.Common;

namespace StokTakibi.API.DTOs.AuditLog;

public class AuditLogQueryDto : PaginationParams
{
    public string? Search { get; set; }

    public int? UserId { get; set; }

    public int? CompanyId { get; set; }

    public string? Action { get; set; }

    public string? TableName { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public string? SortBy { get; set; } = "created_at";

    public bool Desc { get; set; } = true;
}
