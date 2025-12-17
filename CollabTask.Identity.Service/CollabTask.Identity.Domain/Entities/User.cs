namespace CollabTask.Identity.Domain.Entities;

/// <summary>
/// 用户实体
/// </summary>
public class User
{
    public Guid Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // 导航属性
    public List<UserRole> UserRoles { get; set; } = new();

    /// <summary>
    /// 创建用户
    /// </summary>
    public static User Create(string username, string email, string passwordHash)
    {
        return new User
        {
            Id = Guid.NewGuid(),
            Username = username,
            Email = email,
            PasswordHash = passwordHash,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// 更新用户信息
    /// </summary>
    public void Update(string? username = null, string? email = null)
    {
        if (!string.IsNullOrWhiteSpace(username))
            Username = username;

        if (!string.IsNullOrWhiteSpace(email))
            Email = email;

        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 更新密码
    /// </summary>
    public void UpdatePassword(string passwordHash)
    {
        PasswordHash = passwordHash;
        UpdatedAt = DateTime.UtcNow;
    }
}
