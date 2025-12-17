using CollabTask.Identity.Domain.Interfaces;
using CollabTask.Identity.Infrastructure.Data;
using Entities = CollabTask.Identity.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CollabTask.Identity.Infrastructure.Repositories;

/// <summary>
/// 刷新令牌仓储实现
/// </summary>
public class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly IdentityDbContext _context;

    public RefreshTokenRepository(IdentityDbContext context)
    {
        _context = context;
    }

    public async Task<Entities.RefreshToken?> GetByTokenAsync(string token, CancellationToken cancellationToken = default)
    {
        return await _context.RefreshTokens
            .Include(rt => rt.User)
            .AsNoTracking()
            .FirstOrDefaultAsync(rt => rt.Token == token, cancellationToken);
    }

    public async Task<Entities.RefreshToken> SaveAsync(Entities.RefreshToken token, CancellationToken cancellationToken = default)
    {
        if (await _context.RefreshTokens.AnyAsync(rt => rt.Id == token.Id, cancellationToken))
        {
            _context.RefreshTokens.Update(token);
        }
        else
        {
            _context.RefreshTokens.Add(token);
        }

        await _context.SaveChangesAsync(cancellationToken);
        return token;
    }

    public async Task RevokeAsync(Guid tokenId, CancellationToken cancellationToken = default)
    {
        var token = await _context.RefreshTokens.FindAsync(new object[] { tokenId }, cancellationToken);
        if (token != null)
        {
            token.Revoke();
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task RevokeUserTokensAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var tokens = await _context.RefreshTokens
            .Where(rt => rt.UserId == userId && !rt.IsRevoked)
            .ToListAsync(cancellationToken);

        foreach (var token in tokens)
        {
            token.Revoke();
        }

        await _context.SaveChangesAsync(cancellationToken);
    }
}
