using Entities = CollabTask.Team.Domain.Entities;

namespace CollabTask.Team.Domain.Interfaces;

/// <summary>
/// 团队仓储接口
/// </summary>
public interface ITeamRepository
{
    Task<Entities.Team?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<Entities.Team>> GetByOwnerIdAsync(Guid ownerId, CancellationToken cancellationToken = default);
    Task<List<Entities.Team>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<List<Entities.Team>> GetAllAsync(
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);
    Task<int> GetCountAsync(CancellationToken cancellationToken = default);
    Task<Entities.Team> CreateAsync(Entities.Team team, CancellationToken cancellationToken = default);
    Task<Entities.Team> UpdateAsync(Entities.Team team, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}

/// <summary>
/// 团队成员仓储接口
/// </summary>
public interface ITeamMemberRepository
{
    Task<Entities.TeamMember?> GetAsync(Guid teamId, Guid userId, CancellationToken cancellationToken = default);
    Task<List<Entities.TeamMember>> GetByTeamIdAsync(Guid teamId, CancellationToken cancellationToken = default);
    Task<List<Entities.TeamMember>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<Entities.TeamMember> CreateAsync(Entities.TeamMember member, CancellationToken cancellationToken = default);
    Task<Entities.TeamMember> UpdateAsync(Entities.TeamMember member, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid teamId, Guid userId, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid teamId, Guid userId, CancellationToken cancellationToken = default);
}
