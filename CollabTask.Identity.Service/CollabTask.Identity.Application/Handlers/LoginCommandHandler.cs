using CollabTask.Identity.Application.Commands;
using CollabTask.Identity.Application.DTOs;
using CollabTask.Identity.Domain.Interfaces;
using MediatR;

namespace CollabTask.Identity.Application.Handlers;

/// <summary>
/// 登录命令处理器
/// </summary>
public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResponseDto>
{
    private readonly IUserRepository _userRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;

    public LoginCommandHandler(
        IUserRepository userRepository,
        IRefreshTokenRepository refreshTokenRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwtTokenService)
    {
        _userRepository = userRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<AuthResponseDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        // 查找用户
        var user = await _userRepository.GetByUsernameAsync(request.Username, cancellationToken);
        if (user == null)
            throw new UnauthorizedAccessException("Invalid username or password.");

        // 验证密码
        if (!_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid username or password.");

        // 生成 Token
        var roles = user.UserRoles.Select(ur => ur.Role.Name).ToList();
        var accessToken = _jwtTokenService.GenerateAccessToken(user.Id, user.Username, user.Email, roles);
        var refreshTokenValue = _jwtTokenService.GenerateRefreshToken();

        // 保存刷新令牌
        var refreshToken = Domain.Entities.RefreshToken.Create(
            user.Id,
            refreshTokenValue,
            DateTime.UtcNow.AddDays(7)); // 7天有效期
        await _refreshTokenRepository.SaveAsync(refreshToken, cancellationToken);

        return new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshTokenValue,
            ExpiresIn = 900, // 15分钟
            UserId = user.Id,
            Username = user.Username,
            Email = user.Email
        };
    }
}
