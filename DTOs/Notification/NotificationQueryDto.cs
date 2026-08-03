using StokTakibi.API.DTOs.Common;

namespace StokTakibi.API.DTOs.Notification;

public class NotificationQueryDto : PaginationParams
{
    public string? Search { get; set; }

    public int? UserId { get; set; }

    public int? CompanyId { get; set; }

    public bool? IsRead { get; set; }

    public string? Type { get; set; }

    public string? SortBy { get; set; } = "created_at";

    public bool Desc { get; set; } = true;
}
