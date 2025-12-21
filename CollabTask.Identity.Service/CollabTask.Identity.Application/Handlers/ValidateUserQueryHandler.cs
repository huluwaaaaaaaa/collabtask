using CollabTask.Identity.Application.DTOs;
using CollabTask.Identity.Application.Queries;
using CollabTask.Identity.Domain.Interfaces;
using MediatR;

namespace CollabTask.Identity.Application.Handlers;

/// <summary>
/// 验证用户查询处理器
/// </summary>
public class ValidateUserQueryHandler : IRequestHandler<ValidateUserQuery, ValidateUserResponseDto>
{
    private readonly IUserRepository _userRepository;

    public ValidateUserQueryHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<ValidateUserResponseDto> Handle(ValidateUserQuery request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
        
        if (user == null)
        {
            return new ValidateUserResponseDto
            {
                IsValid = false
            };
        }

        return new ValidateUserResponseDto
        {
            IsValid = true,
            UserId = user.Id,
            Username = user.Username,
            Email = user.Email
        };
    }
}
