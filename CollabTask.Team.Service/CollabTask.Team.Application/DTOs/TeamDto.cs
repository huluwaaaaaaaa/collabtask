namespace CollabTask.Team.Application.DTOs;

/// <summary>
/// 团队 DTO
/// </summary>
public class TeamDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid OwnerId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<TeamMemberDto> Members { get; set; } = new();
}

/// <summary>
/// 团队成员 DTO
/// </summary>
public class TeamMemberDto
{
    public Guid TeamId { get; set; }
    public Guid UserId { get; set; }
    public string Role { get; set; } = string.Empty;
    public DateTime JoinedAt { get; set; }
}

/// <summary>
/// 创建团队 DTO
/// </summary>
public class CreateTeamDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}

/// <summary>
/// 更新团队 DTO
/// </summary>
public class UpdateTeamDto
{
    public string? Name { get; set; }
    public string? Description { get; set; }
}

/// <summary>
/// 添加团队成员 DTO
/// </summary>
public class AddTeamMemberDto
{
    public Guid UserId { get; set; }
    public string Role { get; set; } = "Member"; // Owner, Admin, Member
}

/// <summary>
/// 更新成员角色 DTO
/// </summary>
public class UpdateMemberRoleDto
{
    public string Role { get; set; } = string.Empty; // Owner, Admin, Member
}
