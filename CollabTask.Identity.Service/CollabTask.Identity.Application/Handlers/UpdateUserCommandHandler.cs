using CollabTask.Identity.Application.Commands;
using CollabTask.Identity.Application.DTOs;
using CollabTask.Identity.Domain.Interfaces;
using MediatR;

namespace CollabTask.Identity.Application.Handlers;

/// <summary>
/// 更新用户信息命令处理器
/// </summary>
public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, UserDto>
{
    private readonly IUserRepository _userRepository;

    public UpdateUserCommandHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<UserDto> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
        
        if (user == null)
            throw new KeyNotFoundException($"User with ID {request.UserId} not found.");

        // 检查用户名是否已被其他用户使用
        if (!string.IsNullOrWhiteSpace(request.Username) && request.Username != user.Username)
        {
            if (await _userRepository.ExistsByUsernameAsync(request.Username, cancellationToken))
                throw new InvalidOperationException($"Username '{request.Username}' already exists.");
        }

        // 检查邮箱是否已被其他用户使用
        if (!string.IsNullOrWhiteSpace(request.Email) && request.Email != user.Email)
        {
            if (await _userRepository.ExistsByEmailAsync(request.Email, cancellationToken))
                throw new InvalidOperationException($"Email '{request.Email}' already exists.");
        }

        // 更新用户信息
        user.Update(request.Username, request.Email);
        var updatedUser = await _userRepository.UpdateAsync(user, cancellationToken);

        return new UserDto
        {
            Id = updatedUser.Id,
            Username = updatedUser.Username,
            Email = updatedUser.Email,
            CreatedAt = updatedUser.CreatedAt,
            UpdatedAt = updatedUser.UpdatedAt,
            Roles = updatedUser.UserRoles.Select(ur => ur.Role.Name).ToList()
        };
    }
}
