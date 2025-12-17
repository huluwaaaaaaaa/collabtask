using Entities = CollabTask.Identity.Domain.Entities;

namespace CollabTask.Identity.Domain.Interfaces;

/// <summary>
/// 刷新令牌仓储接口
/// </summary>
public interface IRefreshTokenRepository
{
    Task<Entities.RefreshToken?> GetByTokenAsync(string token, CancellationToken cancellationToken = default);
    Task<Entities.RefreshToken> SaveAsync(Entities.RefreshToken token, CancellationToken cancellationToken = default);
    Task RevokeAsync(Guid tokenId, CancellationToken cancellationToken = default);
    Task RevokeUserTokensAsync(Guid userId, CancellationToken cancellationToken = default);
}
