using CollabTask.Identity.Application.DTOs;
using MediatR;

namespace CollabTask.Identity.Application.Queries;

/// <summary>
/// 验证用户查询
/// </summary>
public class ValidateUserQuery : IRequest<ValidateUserResponseDto>
{
    public Guid UserId { get; set; }
}
