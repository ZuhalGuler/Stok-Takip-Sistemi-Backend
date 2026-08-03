using System.ComponentModel.DataAnnotations;

namespace StokTakibi.API.DTOs.Notification;

public class CreateNotificationDto
{
    [Required]
    public int CompanyId { get; set; }

    [Required]
    public int UserId { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Message { get; set; } = string.Empty;

    public string? NotificationType { get; set; }

    public string? RelatedTable { get; set; }

    public int? RelatedId { get; set; }
}
