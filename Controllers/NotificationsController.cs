using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.Notification;
using StokTakibi.API.Interfaces;
using System.Security.Claims;

namespace StokTakibi.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class NotificationsController : ControllerBase
{
    private readonly INotificationService _notificationService;

    public NotificationsController(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    // GET: api/notifications
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<NotificationDto>>>> GetNotifications(
        [FromQuery] NotificationQueryDto query)
    {
        var currentUserId = GetCurrentUserId();
        var isSuperAdmin = IsSuperAdmin();

        if (!isSuperAdmin)
        {
            query.UserId = currentUserId;
        }

        var result = await _notificationService.GetNotificationsAsync(query);

        return Ok(new ApiResponse<PagedResult<NotificationDto>>
        {
            Success = true,
            Message = "Bildirimler başarıyla listelendi.",
            Data = result
        });
    }

    // GET: api/notifications/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<NotificationDto>>> GetNotification(int id)
    {
        var notification = await _notificationService.GetByIdAsync(id);

        if (notification == null)
        {
            return NotFound(new ApiResponse<NotificationDto>
            {
                Success = false,
                Message = "Bildirim bulunamadı."
            });
        }

        var currentUserId = GetCurrentUserId();
        if (!IsSuperAdmin() && notification.UserId != currentUserId)
        {
            return Forbid();
        }

        return Ok(new ApiResponse<NotificationDto>
        {
            Success = true,
            Message = "Bildirim bulundu.",
            Data = notification
        });
    }

    // POST: api/notifications
    [HttpPost]
    public async Task<ActionResult<ApiResponse<NotificationDto>>> CreateNotification(
        [FromBody] CreateNotificationDto dto)
    {
        var notification = await _notificationService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetNotification),
            new { id = notification.Id },
            new ApiResponse<NotificationDto>
            {
                Success = true,
                Message = "Bildirim başarıyla oluşturuldu.",
                Data = notification
            });
    }

    // PUT: api/notifications/5
    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateNotification(
        int id,
        [FromBody] UpdateNotificationDto dto)
    {
        var updated = await _notificationService.UpdateAsync(id, dto);

        if (!updated)
        {
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Bildirim bulunamadı."
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Bildirim başarıyla güncellendi."
        });
    }

    // DELETE: api/notifications/5
    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteNotification(int id)
    {
        var deleted = await _notificationService.DeleteAsync(id);

        if (!deleted)
        {
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Bildirim bulunamadı veya silinemedi."
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Bildirim başarıyla silindi."
        });
    }

    // PUT: api/notifications/5/read
    [HttpPut("{id}/read")]
    public async Task<ActionResult<ApiResponse<object>>> MarkAsRead(int id)
    {
        var updated = await _notificationService.MarkAsReadAsync(id);

        if (!updated)
        {
            return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Bildirim bulunamadı veya zaten okunmuş olarak işaretlenmiş."
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Bildirim okunmuş olarak işaretlendi."
        });
    }

    // PUT: api/notifications/read-all/5
    [HttpPut("read-all/{userId}")]
    public async Task<ActionResult<ApiResponse<object>>> MarkAllAsRead(int userId)
    {
        var count = await _notificationService.MarkAllAsReadAsync(userId);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = $"{count} adet bildirim okunmuş olarak işaretlendi."
        });
    }

    // GET: api/notifications/unread-count/5
    [HttpGet("unread-count/{userId}")]
    public async Task<ActionResult<ApiResponse<int>>> GetUnreadCount(int userId)
    {
        var count = await _notificationService.GetUnreadCountAsync(userId);

        return Ok(new ApiResponse<int>
        {
            Success = true,
            Message = "Okunmamış bildirim sayısı getirildi.",
            Data = count
        });
    }

    private int GetCurrentUserId()
    {
        var claim = User.FindFirst("UserId")
                    ?? User.FindFirst(ClaimTypes.NameIdentifier)
                    ?? User.FindFirst("sub");

        if (claim != null && int.TryParse(claim.Value, out var userId))
        {
            return userId;
        }

        return 0;
    }

    private bool IsSuperAdmin()
    {
        return User.IsInRole("SuperAdmin") ||
               User.HasClaim(c => c.Type == "RoleId" && c.Value == "1");
    }
}
