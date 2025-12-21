using Entities = CollabTask.Notification.Domain.Entities;

namespace CollabTask.Notification.Domain.Interfaces;

/// <summary>
/// 通知仓储接口
/// </summary>
public interface INotificationRepository
{
    Task<Entities.Notification?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<Entities.Notification>> GetByUserIdAsync(
        Guid userId,
        bool? isRead = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);
    Task<int> GetUnreadCountAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<Entities.Notification> CreateAsync(Entities.Notification notification, CancellationToken cancellationToken = default);
    Task<Entities.Notification> UpdateAsync(Entities.Notification notification, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> MarkAllAsReadAsync(Guid userId, CancellationToken cancellationToken = default);
}
