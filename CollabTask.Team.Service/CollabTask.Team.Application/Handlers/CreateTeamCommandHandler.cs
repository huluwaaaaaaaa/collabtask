using AutoMapper;
using CollabTask.Team.Application.Commands;
using CollabTask.Team.Application.DTOs;
using CollabTask.Team.Domain.Interfaces;
using MediatR;

namespace CollabTask.Team.Application.Handlers;

/// <summary>
/// 创建团队命令处理器
/// </summary>
public class CreateTeamCommandHandler : IRequestHandler<CreateTeamCommand, TeamDto>
{
    private readonly ITeamRepository _teamRepository;
    private readonly ITeamMemberRepository _memberRepository;
    private readonly IMapper _mapper;

    public CreateTeamCommandHandler(
        ITeamRepository teamRepository,
        ITeamMemberRepository memberRepository,
        IMapper mapper)
    {
        _teamRepository = teamRepository;
        _memberRepository = memberRepository;
        _mapper = mapper;
    }

    public async Task<TeamDto> Handle(CreateTeamCommand request, CancellationToken cancellationToken)
    {
        var team = Domain.Entities.Team.Create(request.Name, request.OwnerId, request.Description);
        var createdTeam = await _teamRepository.CreateAsync(team, cancellationToken);

        // 自动将创建者添加为Owner
        var ownerMember = Domain.Entities.TeamMember.Create(
            createdTeam.Id,
            request.OwnerId,
            Domain.Enums.TeamMemberRole.Owner);
        await _memberRepository.CreateAsync(ownerMember, cancellationToken);

        // 重新加载团队以包含成员
        var teamWithMembers = await _teamRepository.GetByIdAsync(createdTeam.Id, cancellationToken);
        return _mapper.Map<TeamDto>(teamWithMembers);
    }
}
