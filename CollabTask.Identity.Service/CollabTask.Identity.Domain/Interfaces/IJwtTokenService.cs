namespace CollabTask.Identity.Domain.Interfaces;

/// <summary>
/// JWT Token 服务接口
/// </summary>
public interface IJwtTokenService
{
    string GenerateAccessToken(Guid userId, string username, string email, List<string> roles);
    string GenerateRefreshToken();
}
