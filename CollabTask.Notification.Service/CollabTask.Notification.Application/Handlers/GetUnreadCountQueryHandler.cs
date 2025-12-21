using CollabTask.Notification.Application.Queries;
using CollabTask.Notification.Domain.Interfaces;
using MediatR;

namespace CollabTask.Notification.Application.Handlers;

/// <summary>
/// 获取未读通知数量查询处理器
/// </summary>
public class GetUnreadCountQueryHandler : IRequestHandler<GetUnreadCountQuery, int>
{
    private readonly INotificationRepository _repository;

    public GetUnreadCountQueryHandler(INotificationRepository repository)
    {
        _repository = repository;
    }

    public async Task<int> Handle(GetUnreadCountQuery request, CancellationToken cancellationToken)
    {
        return await _repository.GetUnreadCountAsync(request.UserId, cancellationToken);
    }
}
