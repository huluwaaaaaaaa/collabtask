using CollabTask.Team.Application.Commands;
using CollabTask.Team.Application.DTOs;
using CollabTask.Team.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CollabTask.Team.API.Controllers;

/// <summary>
/// 团队管理控制器
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class TeamsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<TeamsController> _logger;

    public TeamsController(IMediator mediator, ILogger<TeamsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// 获取团队列表
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResultDto<TeamDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResultDto<TeamDto>>> GetTeams(
        [FromQuery] Guid? ownerId,
        [FromQuery] Guid? userId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = new GetTeamsQuery
        {
            OwnerId = ownerId,
            UserId = userId,
            Page = page,
            PageSize = pageSize
        };

        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// 获取当前用户所属的团队列表
    /// </summary>
    [HttpGet("my")]
    [ProducesResponseType(typeof(List<TeamDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<TeamDto>>> GetMyTeams(
        [FromQuery] Guid userId,
        CancellationToken cancellationToken = default)
    {
        var query = new GetUserTeamsQuery { UserId = userId };
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// 根据ID获取团队
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(TeamDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TeamDto>> GetTeamById(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var query = new GetTeamByIdQuery { TeamId = id };
        var result = await _mediator.Send(query, cancellationToken);

        if (result == null)
            return NotFound($"Team with ID {id} not found.");

        return Ok(result);
    }

    /// <summary>
    /// 创建团队
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(TeamDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TeamDto>> CreateTeam(
        [FromBody] CreateTeamDto dto,
        [FromQuery] Guid ownerId,
        CancellationToken cancellationToken = default)
    {
        var command = new CreateTeamCommand
        {
            OwnerId = ownerId,
            Name = dto.Name,
            Description = dto.Description
        };

        var result = await _mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetTeamById), new { id = result.Id }, result);
    }

    /// <summary>
    /// 更新团队信息
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(TeamDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TeamDto>> UpdateTeam(
        Guid id,
        [FromBody] UpdateTeamDto dto,
        CancellationToken cancellationToken = default)
    {
        var command = new UpdateTeamCommand
        {
            TeamId = id,
            Name = dto.Name,
            Description = dto.Description
        };

        var result = await _mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// 删除团队
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteTeam(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var command = new DeleteTeamCommand { TeamId = id };
        var result = await _mediator.Send(command, cancellationToken);

        if (!result)
            return NotFound($"Team with ID {id} not found.");

        return NoContent();
    }

    /// <summary>
    /// 获取团队成员列表
    /// </summary>
    [HttpGet("{teamId}/members")]
    [ProducesResponseType(typeof(List<TeamMemberDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<TeamMemberDto>>> GetTeamMembers(
        Guid teamId,
        CancellationToken cancellationToken = default)
    {
        var query = new GetTeamMembersQuery { TeamId = teamId };
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// 添加团队成员
    /// </summary>
    [HttpPost("{teamId}/members")]
    [ProducesResponseType(typeof(TeamMemberDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TeamMemberDto>> AddTeamMember(
        Guid teamId,
        [FromBody] AddTeamMemberDto dto,
        CancellationToken cancellationToken = default)
    {
        var command = new AddTeamMemberCommand
        {
            TeamId = teamId,
            UserId = dto.UserId,
            Role = dto.Role
        };

        var result = await _mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetTeamMembers), new { teamId }, result);
    }

    /// <summary>
    /// 更新成员角色
    /// </summary>
    [HttpPut("{teamId}/members/{userId}/role")]
    [ProducesResponseType(typeof(TeamMemberDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TeamMemberDto>> UpdateMemberRole(
        Guid teamId,
        Guid userId,
        [FromBody] UpdateMemberRoleDto dto,
        CancellationToken cancellationToken = default)
    {
        var command = new UpdateMemberRoleCommand
        {
            TeamId = teamId,
            UserId = userId,
            Role = dto.Role
        };

        var result = await _mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// 移除团队成员
    /// </summary>
    [HttpDelete("{teamId}/members/{userId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveTeamMember(
        Guid teamId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var command = new RemoveTeamMemberCommand
        {
            TeamId = teamId,
            UserId = userId
        };

        var result = await _mediator.Send(command, cancellationToken);

        if (!result)
            return NotFound($"Member {userId} not found in team {teamId}.");

        return NoContent();
    }
}
