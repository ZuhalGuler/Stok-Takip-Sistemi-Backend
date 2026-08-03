using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.Notification;

namespace StokTakibi.API.Interfaces;

public interface INotificationService
    : IGenericService<NotificationDto, CreateNotificationDto, UpdateNotificationDto>
{
    Task<PagedResult<NotificationDto>> GetNotificationsAsync(NotificationQueryDto query);

    Task<bool> MarkAsReadAsync(int id);

    Task<int> MarkAllAsReadAsync(int userId);

    Task<int> GetUnreadCountAsync(int userId);
}
