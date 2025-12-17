using CollabTask.Identity.Application.DTOs;
using MediatR;

namespace CollabTask.Identity.Application.Commands;

/// <summary>
/// 注册命令
/// </summary>
public class RegisterCommand : IRequest<AuthResponseDto>
{
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
