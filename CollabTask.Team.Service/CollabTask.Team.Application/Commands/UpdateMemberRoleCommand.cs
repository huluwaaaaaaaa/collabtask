using CollabTask.Team.Application.DTOs;
using MediatR;

namespace CollabTask.Team.Application.Commands;

/// <summary>
/// 更新成员角色命令
/// </summary>
public class UpdateMemberRoleCommand : IRequest<TeamMemberDto>
{
    public Guid TeamId { get; set; }
    public Guid UserId { get; set; }
    public string Role { get; set; } = string.Empty;
}
