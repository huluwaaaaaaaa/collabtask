using CollabTask.Team.Application.Commands;
using CollabTask.Team.Domain.Interfaces;
using MediatR;

namespace CollabTask.Team.Application.Handlers;

/// <summary>
/// 删除团队命令处理器
/// </summary>
public class DeleteTeamCommandHandler : IRequestHandler<DeleteTeamCommand, bool>
{
    private readonly ITeamRepository _teamRepository;

    public DeleteTeamCommandHandler(ITeamRepository teamRepository)
    {
        _teamRepository = teamRepository;
    }

    public async Task<bool> Handle(DeleteTeamCommand request, CancellationToken cancellationToken)
    {
        return await _teamRepository.DeleteAsync(request.TeamId, cancellationToken);
    }
}
