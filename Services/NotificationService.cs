using AutoMapper;
using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.Notification;
using StokTakibi.API.Interfaces;
using StokTakibi.API.Models;

namespace StokTakibi.API.Services;

public class NotificationService
    : GenericService<notification, NotificationDto, CreateNotificationDto, UpdateNotificationDto>,
      INotificationService
{
    private readonly INotificationRepository _notificationRepository;

    public NotificationService(
        INotificationRepository notificationRepository,
        IMapper mapper)
        : base(notificationRepository, mapper)
    {
        _notificationRepository = notificationRepository;
    }

    public async Task<PagedResult<NotificationDto>> GetNotificationsAsync(NotificationQueryDto query)
    {
        return await _notificationRepository.GetNotificationsAsync(query);
    }

    public async Task<bool> MarkAsReadAsync(int id)
    {
        var item = await _notificationRepository.GetByIdWithDetailsAsync(id);
        if (item == null || item.is_read == true)
        {
            return false;
        }

        return await _notificationRepository.MarkAsReadAsync(id);
    }

    public async Task<int> MarkAllAsReadAsync(int userId)
    {
        return await _notificationRepository.MarkAllAsReadAsync(userId);
    }

    public async Task<int> GetUnreadCountAsync(int userId)
    {
        return await _notificationRepository.GetUnreadCountAsync(userId);
    }

    public override async Task<NotificationDto> CreateAsync(CreateNotificationDto dto)
    {
        var entity = _mapper.Map<notification>(dto);
        entity.is_read = false;
        entity.created_at = DateTime.Now;

        await _notificationRepository.AddAsync(entity);
        await _notificationRepository.SaveAsync();

        return _mapper.Map<NotificationDto>(entity);
    }
}
