using CollabTask.Team.Application.DTOs;
using MediatR;

namespace CollabTask.Team.Application.Commands;

/// <summary>
/// 更新团队命令
/// </summary>
public class UpdateTeamCommand : IRequest<TeamDto>
{
    public Guid TeamId { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
}
