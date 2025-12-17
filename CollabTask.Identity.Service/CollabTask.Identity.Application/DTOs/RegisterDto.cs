namespace CollabTask.Identity.Application.DTOs;

/// <summary>
/// 注册请求 DTO
/// </summary>
public class RegisterDto
{
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
