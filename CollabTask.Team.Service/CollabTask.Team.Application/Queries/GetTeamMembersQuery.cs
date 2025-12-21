using CollabTask.Team.Application.DTOs;
using MediatR;

namespace CollabTask.Team.Application.Queries;

/// <summary>
/// 获取团队成员列表查询
/// </summary>
public class GetTeamMembersQuery : IRequest<List<TeamMemberDto>>
{
    public Guid TeamId { get; set; }
}
