using CollabTask.Team.Application.DTOs;
using MediatR;

namespace CollabTask.Team.Application.Commands;

/// <summary>
/// 添加团队成员命令
/// </summary>
public class AddTeamMemberCommand : IRequest<TeamMemberDto>
{
    public Guid TeamId { get; set; }
    public Guid UserId { get; set; }
    public string Role { get; set; } = "Member";
}
