using System.ComponentModel.DataAnnotations;

namespace StokTakibi.API.DTOs.Notification;

public class UpdateNotificationDto
{
    [Required]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Message { get; set; } = string.Empty;

    public string? NotificationType { get; set; }

    public bool? IsRead { get; set; }
}
