using AutoMapper;
using CollabTask.Notification.Application.Commands;
using CollabTask.Notification.Application.DTOs;
using CollabTask.Notification.Domain.Interfaces;
using MediatR;

namespace CollabTask.Notification.Application.Handlers;

public class CreateNotificationCommandHandler : IRequestHandler<CreateNotificationCommand, NotificationDto>
{
    private readonly INotificationRepository _repository;
    private readonly IMapper _mapper;

    public CreateNotificationCommandHandler(INotificationRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<NotificationDto> Handle(CreateNotificationCommand request, CancellationToken cancellationToken)
    {
        var type = ParseType(request.Type);
        var notification = Domain.Entities.Notification.Create(request.UserId, request.Title, request.Message, type);
        var created = await _repository.CreateAsync(notification, cancellationToken);
        return _mapper.Map<NotificationDto>(created);
    }

    private static Domain.Entities.NotificationType ParseType(string type)
    {
        return type.ToLower() switch
        {
            "info" => Domain.Entities.NotificationType.Info,
            "warning" => Domain.Entities.NotificationType.Warning,
            "error" => Domain.Entities.NotificationType.Error,
            "success" => Domain.Entities.NotificationType.Success,
            _ => Domain.Entities.NotificationType.Info
        };
    }
}
