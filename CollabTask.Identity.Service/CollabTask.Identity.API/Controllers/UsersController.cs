using CollabTask.Identity.Application.Commands;
using CollabTask.Identity.Application.DTOs;
using CollabTask.Identity.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CollabTask.Identity.API.Controllers;

/// <summary>
/// 用户管理控制器
/// </summary>
[ApiController]
[Route("api/auth/users")]
[Produces("application/json")]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<UsersController> _logger;

    public UsersController(IMediator mediator, ILogger<UsersController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// 根据ID获取用户信息
    /// </summary>
    [HttpGet("{userId}")]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserDto>> GetUserById(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var query = new GetUserByIdQuery { UserId = userId };
        var result = await _mediator.Send(query, cancellationToken);

        if (result == null)
            return NotFound($"User with ID {userId} not found.");

        return Ok(result);
    }

    /// <summary>
    /// 验证用户是否存在
    /// </summary>
    [HttpPost("{userId}/validate")]
    [ProducesResponseType(typeof(ValidateUserResponseDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<ValidateUserResponseDto>> ValidateUser(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var query = new ValidateUserQuery { UserId = userId };
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// 获取当前登录用户信息
    /// </summary>
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<UserDto>> GetCurrentUser(
        CancellationToken cancellationToken = default)
    {
        // 从JWT Token中获取用户ID
        var userIdClaim = User.FindFirst("sub") ?? User.FindFirst("userId");
        if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
            return Unauthorized("Invalid token.");

        var query = new GetUserByIdQuery { UserId = userId };
        var result = await _mediator.Send(query, cancellationToken);

        if (result == null)
            return NotFound($"User not found.");

        return Ok(result);
    }

    /// <summary>
    /// 更新当前用户信息
    /// </summary>
    [HttpPut("me")]
    [Authorize]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<UserDto>> UpdateCurrentUser(
        [FromBody] UpdateUserDto dto,
        CancellationToken cancellationToken = default)
    {
        // 从JWT Token中获取用户ID
        var userIdClaim = User.FindFirst("sub") ?? User.FindFirst("userId");
        if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
            return Unauthorized("Invalid token.");

        var command = new UpdateUserCommand
        {
            UserId = userId,
            Username = dto.Username,
            Email = dto.Email
        };

        var result = await _mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// 修改当前用户密码
    /// </summary>
    [HttpPut("me/password")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ChangePassword(
        [FromBody] ChangePasswordDto dto,
        CancellationToken cancellationToken = default)
    {
        // 从JWT Token中获取用户ID
        var userIdClaim = User.FindFirst("sub") ?? User.FindFirst("userId");
        if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
            return Unauthorized("Invalid token.");

        var command = new ChangePasswordCommand
        {
            UserId = userId,
            CurrentPassword = dto.CurrentPassword,
            NewPassword = dto.NewPassword
        };

        await _mediator.Send(command, cancellationToken);
        return Ok(new { message = "Password changed successfully." });
    }
}
