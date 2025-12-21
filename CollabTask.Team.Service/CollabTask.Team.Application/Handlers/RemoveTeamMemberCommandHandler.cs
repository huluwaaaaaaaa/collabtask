using CollabTask.Team.Application.Commands;
using CollabTask.Team.Domain.Interfaces;
using MediatR;

namespace CollabTask.Team.Application.Handlers;

/// <summary>
/// 移除团队成员命令处理器
/// </summary>
public class RemoveTeamMemberCommandHandler : IRequestHandler<RemoveTeamMemberCommand, bool>
{
    private readonly ITeamMemberRepository _memberRepository;

    public RemoveTeamMemberCommandHandler(ITeamMemberRepository memberRepository)
    {
        _memberRepository = memberRepository;
    }

    public async Task<bool> Handle(RemoveTeamMemberCommand request, CancellationToken cancellationToken)
    {
        return await _memberRepository.DeleteAsync(request.TeamId, request.UserId, cancellationToken);
    }
}
