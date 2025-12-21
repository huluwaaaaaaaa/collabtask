using CollabTask.Notification.Application.DTOs;
using MediatR;

namespace CollabTask.Notification.Application.Queries;

/// <summary>
/// 获取通知列表查询
/// </summary>
public class GetNotificationsQuery : IRequest<PagedResultDto<NotificationDto>>
{
    public Guid UserId { get; set; }
    public bool? IsRead { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

/// <summary>
/// 获取未读通知数量查询
/// </summary>
public class GetUnreadCountQuery : IRequest<int>
{
    public Guid UserId { get; set; }
}
