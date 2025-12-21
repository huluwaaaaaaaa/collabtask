using CollabTask.Team.Domain.Enums;

namespace CollabTask.Team.Domain.Entities;

/// <summary>
/// 团队成员实体
/// </summary>
public class TeamMember
{
    public Guid TeamId { get; set; }
    public Guid UserId { get; set; }
    public TeamMemberRole Role { get; set; }
    public DateTime JoinedAt { get; set; }

    // 导航属性
    public Team? Team { get; set; }

    /// <summary>
    /// 创建团队成员
    /// </summary>
    public static TeamMember Create(Guid teamId, Guid userId, TeamMemberRole role)
    {
        return new TeamMember
        {
            TeamId = teamId,
            UserId = userId,
            Role = role,
            JoinedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// 更新成员角色
    /// </summary>
    public void UpdateRole(TeamMemberRole newRole)
    {
        Role = newRole;
    }
}
