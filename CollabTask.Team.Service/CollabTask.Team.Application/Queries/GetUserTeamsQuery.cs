using CollabTask.Team.Application.DTOs;
using MediatR;

namespace CollabTask.Team.Application.Queries;

/// <summary>
/// 获取用户所属团队列表查询
/// </summary>
public class GetUserTeamsQuery : IRequest<List<TeamDto>>
{
    public Guid UserId { get; set; }
}
