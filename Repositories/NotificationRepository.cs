using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using StokTakibi.API.Data;
using StokTakibi.API.DTOs.Common;
using StokTakibi.API.DTOs.Notification;
using StokTakibi.API.Interfaces;
using StokTakibi.API.Models;

namespace StokTakibi.API.Repositories;

public class NotificationRepository
    : GenericRepository<notification>, INotificationRepository
{
    private readonly IMapper _mapper;

    public NotificationRepository(
        ApplicationDbContext context,
        IMapper mapper)
        : base(context)
    {
        _mapper = mapper;
    }

    public async Task<PagedResult<NotificationDto>> GetNotificationsAsync(NotificationQueryDto query)
    {
        IQueryable<notification> notifications = _context.notifications
            .Include(x => x.company)
            .Include(x => x.user)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            notifications = notifications.Where(x =>
                x.title.Contains(query.Search) ||
                x.message.Contains(query.Search));
        }

        if (query.UserId.HasValue)
        {
            notifications = notifications.Where(x => x.user_id == query.UserId);
        }

        if (query.CompanyId.HasValue)
        {
            notifications = notifications.Where(x => x.company_id == query.CompanyId);
        }

        if (query.IsRead.HasValue)
        {
            notifications = notifications.Where(x => x.is_read == query.IsRead);
        }

        if (!string.IsNullOrWhiteSpace(query.Type))
        {
            notifications = notifications.Where(x => x.notification_type == query.Type);
        }

        notifications = query.SortBy?.ToLower() switch
        {
            "title" => query.Desc ? notifications.OrderByDescending(x => x.title) : notifications.OrderBy(x => x.title),
            "is_read" => query.Desc ? notifications.OrderByDescending(x => x.is_read) : notifications.OrderBy(x => x.is_read),
            _ => query.Desc ? notifications.OrderByDescending(x => x.created_at) : notifications.OrderBy(x => x.created_at)
        };

        var totalCount = await notifications.CountAsync();

        var items = await notifications
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ProjectTo<NotificationDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

        return new PagedResult<NotificationDto>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize
        };
    }

    public async Task<notification?> GetByIdWithDetailsAsync(int id)
    {
        return await _context.notifications
            .Include(x => x.company)
            .Include(x => x.user)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.id == id);
    }

    public async Task<bool> MarkAsReadAsync(int id)
    {
        var item = await _context.notifications.FirstOrDefaultAsync(x => x.id == id);
        if (item == null || item.is_read == true)
            return false;

        item.is_read = true;
        item.read_at = DateTime.Now;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<int> MarkAllAsReadAsync(int userId)
    {
        var unreadItems = await _context.notifications
            .Where(x => x.user_id == userId && (x.is_read == false || x.is_read == null))
            .ToListAsync();

        if (!unreadItems.Any())
            return 0;

        var now = DateTime.Now;
        foreach (var item in unreadItems)
        {
            item.is_read = true;
            item.read_at = now;
        }

        await _context.SaveChangesAsync();
        return unreadItems.Count;
    }

    public async Task<int> GetUnreadCountAsync(int userId)
    {
        return await _context.notifications
            .AsNoTracking()
            .CountAsync(x => x.user_id == userId && (x.is_read == false || x.is_read == null));
    }
}
