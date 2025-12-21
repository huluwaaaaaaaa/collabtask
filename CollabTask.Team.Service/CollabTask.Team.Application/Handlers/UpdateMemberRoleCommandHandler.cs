using AutoMapper;
using CollabTask.Team.Application.Commands;
using CollabTask.Team.Application.DTOs;
using CollabTask.Team.Domain.Interfaces;
using MediatR;

namespace CollabTask.Team.Application.Handlers;

/// <summary>
/// 更新成员角色命令处理器
/// </summary>
public class UpdateMemberRoleCommandHandler : IRequestHandler<UpdateMemberRoleCommand, TeamMemberDto>
{
    private readonly ITeamMemberRepository _memberRepository;
    private readonly IMapper _mapper;

    public UpdateMemberRoleCommandHandler(ITeamMemberRepository memberRepository, IMapper mapper)
    {
        _memberRepository = memberRepository;
        _mapper = mapper;
    }

    public async Task<TeamMemberDto> Handle(UpdateMemberRoleCommand request, CancellationToken cancellationToken)
    {
        var member = await _memberRepository.GetAsync(request.TeamId, request.UserId, cancellationToken);
        if (member == null)
            throw new KeyNotFoundException($"Member {request.UserId} not found in team {request.TeamId}.");

        var newRole = ParseRole(request.Role);
        member.UpdateRole(newRole);
        var updatedMember = await _memberRepository.UpdateAsync(member, cancellationToken);

        return _mapper.Map<TeamMemberDto>(updatedMember);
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
