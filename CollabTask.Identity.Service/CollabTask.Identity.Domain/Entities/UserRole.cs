namespace CollabTask.Identity.Domain.Entities;

/// <summary>
/// 用户角色关联实体
/// </summary>
public class UserRole
{
    public Guid UserId { get; set; }
    public Guid RoleId { get; set; }
    public DateTime AssignedAt { get; set; }

    // 导航属性
    public User User { get; set; } = null!;
    public Role Role { get; set; } = null!;

    /// <summary>
    /// 创建用户角色关联
    /// </summary>
    public static UserRole Create(Guid userId, Guid roleId)
    {
        return new UserRole
        {
            UserId = userId,
            RoleId = roleId,
            AssignedAt = DateTime.UtcNow
        };
    }
}
