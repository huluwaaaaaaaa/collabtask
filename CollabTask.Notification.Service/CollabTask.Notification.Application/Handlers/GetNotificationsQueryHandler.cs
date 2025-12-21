using AutoMapper;
using CollabTask.Notification.Application.DTOs;
using CollabTask.Notification.Application.Queries;
using CollabTask.Notification.Domain.Interfaces;
using MediatR;

namespace CollabTask.Notification.Application.Handlers;

/// <summary>
/// 获取通知列表查询处理器
/// </summary>
public class GetNotificationsQueryHandler : IRequestHandler<GetNotificationsQuery, PagedResultDto<NotificationDto>>
{
    private readonly INotificationRepository _repository;
    private readonly IMapper _mapper;

    public GetNotificationsQueryHandler(INotificationRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<PagedResultDto<NotificationDto>> Handle(GetNotificationsQuery request, CancellationToken cancellationToken)
    {
        var notifications = await _repository.GetByUserIdAsync(
            request.UserId,
            request.IsRead,
            request.Page,
            request.PageSize,
            cancellationToken);

        // 计算总数（简化实现，实际应该从repository获取）
        var totalCount = notifications.Count;

        return new PagedResultDto<NotificationDto>
        {
            Items = _mapper.Map<List<NotificationDto>>(notifications),
            TotalCount = totalCount,
            Page = request.Page,
            PageSize = request.PageSize
        };
    }
}
