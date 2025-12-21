using CollabTask.Notification.Application.DTOs;
using MediatR;

namespace CollabTask.Notification.Application.Commands;

/// <summary>
/// 创建通知命令
/// </summary>
public class CreateNotificationCommand : IRequest<NotificationDto>
{
    public Guid UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string Type { get; set; } = "Info";
}
