using AutoMapper;
using CollabTask.Team.Application.Commands;
using CollabTask.Team.Application.DTOs;
using CollabTask.Team.Domain.Interfaces;
using MediatR;

namespace CollabTask.Team.Application.Handlers;

/// <summary>
/// 添加团队成员命令处理器
/// </summary>
public class AddTeamMemberCommandHandler : IRequestHandler<AddTeamMemberCommand, TeamMemberDto>
{
    private readonly ITeamRepository _teamRepository;
    private readonly ITeamMemberRepository _memberRepository;
    private readonly IMapper _mapper;

    public AddTeamMemberCommandHandler(
        ITeamRepository teamRepository,
        ITeamMemberRepository memberRepository,
        IMapper mapper)
    {
        _teamRepository = teamRepository;
        _memberRepository = memberRepository;
        _mapper = mapper;
    }

    public async Task<TeamMemberDto> Handle(AddTeamMemberCommand request, CancellationToken cancellationToken)
    {
        var team = await _teamRepository.GetByIdAsync(request.TeamId, cancellationToken);
        if (team == null)
            throw new KeyNotFoundException($"Team with ID {request.TeamId} not found.");

        if (await _memberRepository.ExistsAsync(request.TeamId, request.UserId, cancellationToken))
            throw new InvalidOperationException($"User {request.UserId} is already a member of team {request.TeamId}.");

        var role = ParseRole(request.Role);
        var member = Domain.Entities.TeamMember.Create(request.TeamId, request.UserId, role);
        var createdMember = await _memberRepository.CreateAsync(member, cancellationToken);

        return _mapper.Map<TeamMemberDto>(createdMember);
    }

    private static Domain.Enums.TeamMemberRole ParseRole(string role)
    {
        return role.ToLower() switch
        {
            "owner" => Domain.Enums.TeamMemberRole.Owner,
            "admin" => Domain.Enums.TeamMemberRole.Admin,
            "member" => Domain.Enums.TeamMemberRole.Member,
            _ => throw new ArgumentException($"Invalid role: {role}")
        };
    }
}
