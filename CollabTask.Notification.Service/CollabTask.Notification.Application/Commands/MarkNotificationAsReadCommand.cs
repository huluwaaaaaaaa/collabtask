using CollabTask.Notification.Application.DTOs;
using MediatR;

namespace CollabTask.Notification.Application.Commands;

/// <summary>
/// 标记通知为已读命令
/// </summary>
public class MarkNotificationAsReadCommand : IRequest<NotificationDto>
{
    public Guid NotificationId { get; set; }
}
