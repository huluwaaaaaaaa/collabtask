namespace CollabTask.Identity.Application.DTOs;

/// <summary>
/// 用户信息 DTO
/// </summary>
public class UserDto
{
    public Guid Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<string> Roles { get; set; } = new();
}

/// <summary>
/// 更新用户信息 DTO
/// </summary>
public class UpdateUserDto
{
    public string? Username { get; set; }
    public string? Email { get; set; }
}

/// <summary>
/// 修改密码 DTO
/// </summary>
public class ChangePasswordDto
{
    public string CurrentPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
}

/// <summary>
/// 验证用户响应 DTO
/// </summary>
public class ValidateUserResponseDto
{
    public bool IsValid { get; set; }
    public Guid? UserId { get; set; }
    public string? Username { get; set; }
    public string? Email { get; set; }
}
