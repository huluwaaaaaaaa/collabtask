namespace CollabTask.Notification.Domain.Entities;

/// <summary>
/// 通知实体
/// </summary>
public class Notification
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public NotificationType Type { get; set; }
    public bool IsRead { get; set; }
    public DateTime? ReadAt { get; set; }
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// 创建通知
    /// </summary>
    public static Notification Create(Guid userId, string title, string message, NotificationType type)
    {
        return new Notification
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Title = title,
            Message = message,
            Type = type,
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// 标记为已读
    /// </summary>
    public void MarkAsRead()
    {
        IsRead = true;
        ReadAt = DateTime.UtcNow;
    }
}

/// <summary>
/// 通知类型
/// </summary>
public enum NotificationType
{
    Info = 0,
    Warning = 1,
    Error = 2,
    Success = 3
}
