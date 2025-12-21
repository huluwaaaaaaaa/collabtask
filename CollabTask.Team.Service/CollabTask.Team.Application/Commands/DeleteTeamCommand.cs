using MediatR;

namespace CollabTask.Team.Application.Commands;

/// <summary>
/// 删除团队命令
/// </summary>
public class DeleteTeamCommand : IRequest<bool>
{
    public Guid TeamId { get; set; }
}
