using CollabTask.Identity.Application.DTOs;
using MediatR;

namespace CollabTask.Identity.Application.Commands;

/// <summary>
/// 刷新令牌命令
/// </summary>
public class RefreshTokenCommand : IRequest<AuthResponseDto>
{
    public string RefreshToken { get; set; } = string.Empty;
}
