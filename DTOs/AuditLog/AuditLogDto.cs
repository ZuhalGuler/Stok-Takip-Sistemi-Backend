namespace StokTakibi.API.DTOs.AuditLog;

public class AuditLogDto
{
    public long Id { get; set; }

    public int? CompanyId { get; set; }

    public string? CompanyName { get; set; }

    public int? UserId { get; set; }

    public string? UserName { get; set; }

    public string ActionType { get; set; } = string.Empty;

    public string TableName { get; set; } = string.Empty;

    public long? RecordId { get; set; }

    public string? OldData { get; set; }

    public string? NewData { get; set; }

    public string? IpAddress { get; set; }

    public string? UserAgent { get; set; }

    public DateTime? CreatedAt { get; set; }
}
