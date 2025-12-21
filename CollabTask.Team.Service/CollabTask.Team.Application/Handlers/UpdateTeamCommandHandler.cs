using AutoMapper;
using CollabTask.Team.Application.Commands;
using CollabTask.Team.Application.DTOs;
using CollabTask.Team.Domain.Interfaces;
using MediatR;

namespace CollabTask.Team.Application.Handlers;

/// <summary>
/// 更新团队命令处理器
/// </summary>
public class UpdateTeamCommandHandler : IRequestHandler<UpdateTeamCommand, TeamDto>
{
    private readonly ITeamRepository _teamRepository;
    private readonly IMapper _mapper;

    public UpdateTeamCommandHandler(ITeamRepository teamRepository, IMapper mapper)
    {
        _teamRepository = teamRepository;
        _mapper = mapper;
    }

    public async Task<TeamDto> Handle(UpdateTeamCommand request, CancellationToken cancellationToken)
    {
        var team = await _teamRepository.GetByIdAsync(request.TeamId, cancellationToken);
        if (team == null)
            throw new KeyNotFoundException($"Team with ID {request.TeamId} not found.");

        team.Update(request.Name, request.Description);
        var updatedTeam = await _teamRepository.UpdateAsync(team, cancellationToken);

        // 重新加载以包含成员
        var teamWithMembers = await _teamRepository.GetByIdAsync(updatedTeam.Id, cancellationToken);
        return _mapper.Map<TeamDto>(teamWithMembers);
    }
}
