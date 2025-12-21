using MediatR;

namespace CollabTask.Team.Application.Commands;

/// <summary>
/// 移除团队成员命令
/// </summary>
public class RemoveTeamMemberCommand : IRequest<bool>
{
    public Guid TeamId { get; set; }
    public Guid UserId { get; set; }
}
