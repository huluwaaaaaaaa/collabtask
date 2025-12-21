using CollabTask.Notification.Application.Commands;
using CollabTask.Notification.Domain.Interfaces;
using MediatR;

namespace CollabTask.Notification.Application.Handlers;

/// <summary>
/// 删除通知命令处理器
/// </summary>
public class DeleteNotificationCommandHandler : IRequestHandler<DeleteNotificationCommand, bool>
{
    private readonly INotificationRepository _repository;

    public DeleteNotificationCommandHandler(INotificationRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(DeleteNotificationCommand request, CancellationToken cancellationToken)
    {
        return await _repository.DeleteAsync(request.NotificationId, cancellationToken);
    }
}
