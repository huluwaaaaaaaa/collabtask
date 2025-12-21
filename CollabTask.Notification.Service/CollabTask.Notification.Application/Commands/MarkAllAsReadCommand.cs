using MediatR;

namespace CollabTask.Notification.Application.Commands;

/// <summary>
/// 标记所有通知为已读命令
/// </summary>
public class MarkAllAsReadCommand : IRequest<bool>
{
    public Guid UserId { get; set; }
}
