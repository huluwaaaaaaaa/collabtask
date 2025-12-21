using CollabTask.Team.Application.DTOs;
using MediatR;

namespace CollabTask.Team.Application.Queries;

/// <summary>
/// 根据ID获取团队查询
/// </summary>
public class GetTeamByIdQuery : IRequest<TeamDto?>
{
    public Guid TeamId { get; set; }
}
