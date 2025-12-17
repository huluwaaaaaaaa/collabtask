using CollabTask.Identity.Application.DTOs;
using MediatR;

namespace CollabTask.Identity.Application.Commands;

/// <summary>
/// 登录命令
/// </summary>
public class LoginCommand : IRequest<AuthResponseDto>
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
