namespace CollabTask.Identity.Application.DTOs;

/// <summary>
/// 登录请求 DTO
/// </summary>
public class LoginDto
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
