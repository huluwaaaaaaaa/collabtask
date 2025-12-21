using CollabTask.Notification.Application.Commands;
using CollabTask.Notification.Domain.Interfaces;
using MediatR;

namespace CollabTask.Notification.Application.Handlers;

/// <summary>
/// 标记所有通知为已读命令处理器
/// </summary>
public class MarkAllAsReadCommandHandler : IRequestHandler<MarkAllAsReadCommand, bool>
{
    private readonly INotificationRepository _repository;

    public MarkAllAsReadCommandHandler(INotificationRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(MarkAllAsReadCommand request, CancellationToken cancellationToken)
    {
        return await _repository.MarkAllAsReadAsync(request.UserId, cancellationToken);
    }
}
