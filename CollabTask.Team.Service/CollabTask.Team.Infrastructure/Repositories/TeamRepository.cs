using CollabTask.Team.Domain.Interfaces;
using CollabTask.Team.Infrastructure.Data;
using Entities = CollabTask.Team.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CollabTask.Team.Infrastructure.Repositories;

/// <summary>
/// 团队仓储实现
/// </summary>
public class TeamRepository : ITeamRepository
{
    private readonly TeamDbContext _context;

    public TeamRepository(TeamDbContext context)
    {
        _context = context;
    }

    public async Task<Entities.Team?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Teams
            .Include(t => t.Members)
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    public async Task<List<Entities.Team>> GetByOwnerIdAsync(Guid ownerId, CancellationToken cancellationToken = default)
    {
        return await _context.Teams
            .Include(t => t.Members)
            .AsNoTracking()
            .Where(t => t.OwnerId == ownerId)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Entities.Team>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.Teams
            .Include(t => t.Members)
            .AsNoTracking()
            .Where(t => t.Members.Any(m => m.UserId == userId))
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Entities.Team>> GetAllAsync(
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var skip = (page - 1) * pageSize;
        return await _context.Teams
            .Include(t => t.Members)
            .AsNoTracking()
            .OrderByDescending(t => t.CreatedAt)
            .Skip(skip)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> GetCountAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Teams
            .AsNoTracking()
            .CountAsync(cancellationToken);
    }

    public async Task<Entities.Team> CreateAsync(Entities.Team team, CancellationToken cancellationToken = default)
    {
        team.CreatedAt = DateTime.UtcNow;
        team.UpdatedAt = DateTime.UtcNow;

        _context.Teams.Add(team);
        await _context.SaveChangesAsync(cancellationToken);
        return team;
    }

    public async Task<Entities.Team> UpdateAsync(Entities.Team team, CancellationToken cancellationToken = default)
    {
        team.UpdatedAt = DateTime.UtcNow;

        _context.Teams.Update(team);
        await _context.SaveChangesAsync(cancellationToken);
        return team;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var team = await _context.Teams.FindAsync(new object[] { id }, cancellationToken);
        if (team == null)
            return false;

        _context.Teams.Remove(team);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Teams
            .AnyAsync(t => t.Id == id, cancellationToken);
    }
}
