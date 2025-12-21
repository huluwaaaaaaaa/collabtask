using CollabTask.Team.Application.DTOs;
using MediatR;

namespace CollabTask.Team.Application.Commands;

/// <summary>
/// 创建团队命令
/// </summary>
public class CreateTeamCommand : IRequest<TeamDto>
{
    public Guid OwnerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}
