using CollabTask.Identity.Application.Commands;
using CollabTask.Identity.Application.DTOs;
using CollabTask.Identity.Domain.Interfaces;
using MediatR;

namespace CollabTask.Identity.Application.Handlers;

/// <summary>
/// 注册命令处理器
/// </summary>
public class RegisterCommandHandler : IRequestHandler<RegisterCommand, AuthResponseDto>
{
    private readonly IUserRepository _userRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;

    public RegisterCommandHandler(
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

    public async Task<AuthResponseDto> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        // 检查用户名是否已存在
        if (await _userRepository.ExistsByUsernameAsync(request.Username, cancellationToken))
            throw new InvalidOperationException($"Username '{request.Username}' already exists.");

        // 检查邮箱是否已存在
        if (await _userRepository.ExistsByEmailAsync(request.Email, cancellationToken))
            throw new InvalidOperationException($"Email '{request.Email}' already exists.");

        // 创建用户
        var passwordHash = _passwordHasher.HashPassword(request.Password);
        var user = Domain.Entities.User.Create(request.Username, request.Email, passwordHash);
        var createdUser = await _userRepository.CreateAsync(user, cancellationToken);

        // 生成 Token
        var roles = new List<string>(); // 默认无角色，后续可以添加
        var accessToken = _jwtTokenService.GenerateAccessToken(createdUser.Id, createdUser.Username, createdUser.Email, roles);
        var refreshTokenValue = _jwtTokenService.GenerateRefreshToken();

        // 保存刷新令牌
        var refreshToken = Domain.Entities.RefreshToken.Create(
            createdUser.Id,
            refreshTokenValue,
            DateTime.UtcNow.AddDays(7)); // 7天有效期
        await _refreshTokenRepository.SaveAsync(refreshToken, cancellationToken);

        return new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshTokenValue,
            ExpiresIn = 900, // 15分钟
            UserId = createdUser.Id,
            Username = createdUser.Username,
            Email = createdUser.Email
        };
    }
}
