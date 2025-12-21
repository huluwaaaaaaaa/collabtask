using AutoMapper;
using CollabTask.Team.Application.DTOs;
using CollabTask.Team.Application.Queries;
using CollabTask.Team.Domain.Interfaces;
using MediatR;

namespace CollabTask.Team.Application.Handlers;

/// <summary>
/// 获取团队列表查询处理器
/// </summary>
public class GetTeamsQueryHandler : IRequestHandler<GetTeamsQuery, PagedResultDto<TeamDto>>
{
    private readonly ITeamRepository _teamRepository;
    private readonly IMapper _mapper;

    public GetTeamsQueryHandler(ITeamRepository teamRepository, IMapper mapper)
    {
        _teamRepository = teamRepository;
        _mapper = mapper;
    }

    public async Task<PagedResultDto<TeamDto>> Handle(GetTeamsQuery request, CancellationToken cancellationToken)
    {
        List<Domain.Entities.Team> teams;
        int totalCount;

        if (request.OwnerId.HasValue)
        {
            teams = await _teamRepository.GetByOwnerIdAsync(request.OwnerId.Value, cancellationToken);
            totalCount = teams.Count;
        }
        else if (request.UserId.HasValue)
        {
            teams = await _teamRepository.GetByUserIdAsync(request.UserId.Value, cancellationToken);
            totalCount = teams.Count;
        }
        else
        {
            teams = await _teamRepository.GetAllAsync(request.Page, request.PageSize, cancellationToken);
            totalCount = await _teamRepository.GetCountAsync(cancellationToken);
        }

        return new PagedResultDto<TeamDto>
        {
            Items = _mapper.Map<List<TeamDto>>(teams),
            TotalCount = totalCount,
            Page = request.Page,
            PageSize = request.PageSize
        };
    }
}
