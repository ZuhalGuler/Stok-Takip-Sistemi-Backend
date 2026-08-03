namespace StokTakibi.API.DTOs.Notification;

public class NotificationDto
{
    public int Id { get; set; }

    public int CompanyId { get; set; }

    public string? CompanyName { get; set; }

    public int UserId { get; set; }

    public string? UserName { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    public string? NotificationType { get; set; }

    public string? RelatedTable { get; set; }

    public int? RelatedId { get; set; }

    public bool? IsRead { get; set; }

    public DateTime? ReadAt { get; set; }

    public DateTime? CreatedAt { get; set; }
}
