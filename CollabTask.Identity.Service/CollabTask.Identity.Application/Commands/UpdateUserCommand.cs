using CollabTask.Identity.Application.DTOs;
using MediatR;

namespace CollabTask.Identity.Application.Commands;

/// <summary>
/// 更新用户信息命令
/// </summary>
public class UpdateUserCommand : IRequest<UserDto>
{
    public Guid UserId { get; set; }
    public string? Username { get; set; }
    public string? Email { get; set; }
}
