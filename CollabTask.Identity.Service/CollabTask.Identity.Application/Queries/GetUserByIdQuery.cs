using CollabTask.Identity.Application.DTOs;
using MediatR;

namespace CollabTask.Identity.Application.Queries;

/// <summary>
/// 根据ID获取用户查询
/// </summary>
public class GetUserByIdQuery : IRequest<UserDto?>
{
    public Guid UserId { get; set; }
}
