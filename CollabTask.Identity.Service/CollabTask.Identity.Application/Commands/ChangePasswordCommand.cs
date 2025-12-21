using MediatR;

namespace CollabTask.Identity.Application.Commands;

/// <summary>
/// 修改密码命令
/// </summary>
public class ChangePasswordCommand : IRequest<bool>
{
    public Guid UserId { get; set; }
    public string CurrentPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
}
