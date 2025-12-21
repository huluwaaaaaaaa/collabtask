using AutoMapper;
using CollabTask.Team.Application.DTOs;
using CollabTask.Team.Application.Queries;
using CollabTask.Team.Domain.Interfaces;
using MediatR;

namespace CollabTask.Team.Application.Handlers;

/// <summary>
/// 获取团队成员列表查询处理器
/// </summary>
public class GetTeamMembersQueryHandler : IRequestHandler<GetTeamMembersQuery, List<TeamMemberDto>>
{
    private readonly ITeamMemberRepository _memberRepository;
    private readonly IMapper _mapper;

    public GetTeamMembersQueryHandler(ITeamMemberRepository memberRepository, IMapper mapper)
    {
        _memberRepository = memberRepository;
        _mapper = mapper;
    }

    public async Task<List<TeamMemberDto>> Handle(GetTeamMembersQuery request, CancellationToken cancellationToken)
    {
        var members = await _memberRepository.GetByTeamIdAsync(request.TeamId, cancellationToken);
        return _mapper.Map<List<TeamMemberDto>>(members);
    }
}
