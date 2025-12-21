using AutoMapper;
using CollabTask.Team.Application.DTOs;
using CollabTask.Team.Application.Queries;
using CollabTask.Team.Domain.Interfaces;
using MediatR;

namespace CollabTask.Team.Application.Handlers;

/// <summary>
/// 根据ID获取团队查询处理器
/// </summary>
public class GetTeamByIdQueryHandler : IRequestHandler<GetTeamByIdQuery, TeamDto?>
{
    private readonly ITeamRepository _teamRepository;
    private readonly IMapper _mapper;

    public GetTeamByIdQueryHandler(ITeamRepository teamRepository, IMapper mapper)
    {
        _teamRepository = teamRepository;
        _mapper = mapper;
    }

    public async Task<TeamDto?> Handle(GetTeamByIdQuery request, CancellationToken cancellationToken)
    {
        var team = await _teamRepository.GetByIdAsync(request.TeamId, cancellationToken);
        return team == null ? null : _mapper.Map<TeamDto>(team);
    }
}
