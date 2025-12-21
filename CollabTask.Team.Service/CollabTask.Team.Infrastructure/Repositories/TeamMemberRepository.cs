using CollabTask.Team.Domain.Interfaces;
using CollabTask.Team.Infrastructure.Data;
using Entities = CollabTask.Team.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CollabTask.Team.Infrastructure.Repositories;

/// <summary>
/// 团队成员仓储实现
/// </summary>
public class TeamMemberRepository : ITeamMemberRepository
{
    private readonly TeamDbContext _context;

    public TeamMemberRepository(TeamDbContext context)
    {
        _context = context;
    }

    public async Task<Entities.TeamMember?> GetAsync(Guid teamId, Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.TeamMembers
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.TeamId == teamId && m.UserId == userId, cancellationToken);
    }

    public async Task<List<Entities.TeamMember>> GetByTeamIdAsync(Guid teamId, CancellationToken cancellationToken = default)
    {
        return await _context.TeamMembers
            .AsNoTracking()
            .Where(m => m.TeamId == teamId)
            .OrderBy(m => m.JoinedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Entities.TeamMember>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.TeamMembers
            .AsNoTracking()
            .Where(m => m.UserId == userId)
            .OrderBy(m => m.JoinedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Entities.TeamMember> CreateAsync(Entities.TeamMember member, CancellationToken cancellationToken = default)
    {
        member.JoinedAt = DateTime.UtcNow;

        _context.TeamMembers.Add(member);
        await _context.SaveChangesAsync(cancellationToken);
        return member;
    }

    public async Task<Entities.TeamMember> UpdateAsync(Entities.TeamMember member, CancellationToken cancellationToken = default)
    {
        _context.TeamMembers.Update(member);
        await _context.SaveChangesAsync(cancellationToken);
        return member;
    }

    public async Task<bool> DeleteAsync(Guid teamId, Guid userId, CancellationToken cancellationToken = default)
    {
        var member = await _context.TeamMembers
            .FirstOrDefaultAsync(m => m.TeamId == teamId && m.UserId == userId, cancellationToken);
        
        if (member == null)
            return false;

        _context.TeamMembers.Remove(member);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> ExistsAsync(Guid teamId, Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.TeamMembers
            .AnyAsync(m => m.TeamId == teamId && m.UserId == userId, cancellationToken);
    }
}
