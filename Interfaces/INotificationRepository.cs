using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.Notification;
using StokTakibi.API.Models;

namespace StokTakibi.API.Interfaces;

public interface INotificationRepository : IGenericRepository<notification>
{
    Task<PagedResult<NotificationDto>> GetNotificationsAsync(NotificationQueryDto query);

    Task<notification?> GetByIdWithDetailsAsync(int id);

    Task<bool> MarkAsReadAsync(int id);

    Task<int> MarkAllAsReadAsync(int userId);

    Task<int> GetUnreadCountAsync(int userId);
}
