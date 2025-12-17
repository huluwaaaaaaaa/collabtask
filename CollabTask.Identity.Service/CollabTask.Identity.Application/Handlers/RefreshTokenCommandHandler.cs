using CollabTask.Identity.Application.Commands;
using CollabTask.Identity.Application.DTOs;
using CollabTask.Identity.Domain.Interfaces;
using MediatR;

namespace CollabTask.Identity.Application.Handlers;

/// <summary>
/// 刷新令牌命令处理器
/// </summary>
public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, AuthResponseDto>
{
    private readonly IUserRepository _userRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IJwtTokenService _jwtTokenService;

    public RefreshTokenCommandHandler(
        IUserRepository userRepository,
        IRefreshTokenRepository refreshTokenRepository,
        IJwtTokenService jwtTokenService)
    {
        _userRepository = userRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<AuthResponseDto> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        // 查找刷新令牌
        var refreshToken = await _refreshTokenRepository.GetByTokenAsync(request.RefreshToken, cancellationToken);
        if (refreshToken == null || !refreshToken.IsValid())
            throw new UnauthorizedAccessException("Invalid or expired refresh token.");

        // 获取用户
        var user = await _userRepository.GetByIdAsync(refreshToken.UserId, cancellationToken);
        if (user == null)
            throw new UnauthorizedAccessException("User not found.");

        // 撤销旧令牌
        await _refreshTokenRepository.RevokeAsync(refreshToken.Id, cancellationToken);

        // 生成新 Token
        var roles = user.UserRoles.Select(ur => ur.Role.Name).ToList();
        var accessToken = _jwtTokenService.GenerateAccessToken(user.Id, user.Username, user.Email, roles);
        var newRefreshTokenValue = _jwtTokenService.GenerateRefreshToken();

        // 保存新刷新令牌
        var newRefreshToken = Domain.Entities.RefreshToken.Create(
            user.Id,
            newRefreshTokenValue,
            DateTime.UtcNow.AddDays(7));
        await _refreshTokenRepository.SaveAsync(newRefreshToken, cancellationToken);

        return new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = newRefreshTokenValue,
            ExpiresIn = 900, // 15分钟
            UserId = user.Id,
            Username = user.Username,
            Email = user.Email
        };
    }
}
