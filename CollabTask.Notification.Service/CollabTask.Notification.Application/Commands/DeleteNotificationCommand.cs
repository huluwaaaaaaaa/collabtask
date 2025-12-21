using MediatR;

namespace CollabTask.Notification.Application.Commands;

/// <summary>
/// 删除通知命令
/// </summary>
public class DeleteNotificationCommand : IRequest<bool>
{
    public Guid NotificationId { get; set; }
}
