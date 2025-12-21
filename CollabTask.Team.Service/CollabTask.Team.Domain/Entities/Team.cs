namespace CollabTask.Team.Domain.Entities;

/// <summary>
/// 团队实体
/// </summary>
public class Team
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid OwnerId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // 导航属性
    public List<TeamMember> Members { get; set; } = new();

    /// <summary>
    /// 创建团队
    /// </summary>
    public static Team Create(string name, Guid ownerId, string? description = null)
    {
        return new Team
        {
            Id = Guid.NewGuid(),
            Name = name,
            Description = description,
            OwnerId = ownerId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// 更新团队信息
    /// </summary>
    public void Update(string? name = null, string? description = null)
    {
        if (!string.IsNullOrWhiteSpace(name))
            Name = name;

        if (description != null)
            Description = description;

        UpdatedAt = DateTime.UtcNow;
    }
}
