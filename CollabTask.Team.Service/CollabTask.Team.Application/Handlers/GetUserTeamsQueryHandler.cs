using AutoMapper;
using CollabTask.Team.Application.DTOs;
using CollabTask.Team.Application.Queries;
using CollabTask.Team.Domain.Interfaces;
using MediatR;

namespace CollabTask.Team.Application.Handlers;

/// <summary>
/// 获取用户所属团队列表查询处理器
/// </summary>
public class GetUserTeamsQueryHandler : IRequestHandler<GetUserTeamsQuery, List<TeamDto>>
{
    private readonly ITeamRepository _teamRepository;
    private readonly IMapper _mapper;

    public GetUserTeamsQueryHandler(ITeamRepository teamRepository, IMapper mapper)
    {
        _teamRepository = teamRepository;
        _mapper = mapper;
    }

    public async Task<List<TeamDto>> Handle(GetUserTeamsQuery request, CancellationToken cancellationToken)
    {
        var teams = await _teamRepository.GetByUserIdAsync(request.UserId, cancellationToken);
        return _mapper.Map<List<TeamDto>>(teams);
    }
}
