using AutoMapper;
using CollabTask.Notification.Application.Commands;
using CollabTask.Notification.Application.DTOs;
using CollabTask.Notification.Domain.Interfaces;
using MediatR;

namespace CollabTask.Notification.Application.Handlers;

/// <summary>
/// 标记通知为已读命令处理器
/// </summary>
public class MarkNotificationAsReadCommandHandler : IRequestHandler<MarkNotificationAsReadCommand, NotificationDto>
{
    private readonly INotificationRepository _repository;
    private readonly IMapper _mapper;

    public MarkNotificationAsReadCommandHandler(INotificationRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<NotificationDto> Handle(MarkNotificationAsReadCommand request, CancellationToken cancellationToken)
    {
        var notification = await _repository.GetByIdAsync(request.NotificationId, cancellationToken);
        if (notification == null)
            throw new KeyNotFoundException($"Notification with ID {request.NotificationId} not found.");

        notification.MarkAsRead();
        var updated = await _repository.UpdateAsync(notification, cancellationToken);

        return _mapper.Map<NotificationDto>(updated);
    }
}
