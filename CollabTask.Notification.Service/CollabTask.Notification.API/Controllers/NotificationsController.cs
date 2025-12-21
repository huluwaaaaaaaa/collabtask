using CollabTask.Notification.Application.Commands;
using CollabTask.Notification.Application.DTOs;
using CollabTask.Notification.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CollabTask.Notification.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class NotificationsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<NotificationsController> _logger;

    public NotificationsController(IMediator mediator, ILogger<NotificationsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResultDto<NotificationDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResultDto<NotificationDto>>> GetNotifications(
        [FromQuery] Guid userId,
        [FromQuery] bool? isRead,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = new GetNotificationsQuery { UserId = userId, IsRead = isRead, Page = page, PageSize = pageSize };
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    [HttpGet("unread-count")]
    [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
    public async Task<ActionResult<int>> GetUnreadCount(
        [FromQuery] Guid userId,
        CancellationToken cancellationToken = default)
    {
        var query = new GetUnreadCountQuery { UserId = userId };
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(NotificationDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<NotificationDto>> CreateNotification(
        [FromBody] CreateNotificationDto dto,
        CancellationToken cancellationToken = default)
    {
        var command = new CreateNotificationCommand
        {
            UserId = dto.UserId,
            Title = dto.Title,
            Message = dto.Message,
            Type = dto.Type
        };
        var result = await _mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetNotifications), new { userId = result.UserId }, result);
    }

    [HttpPut("{id}/read")]
    [ProducesResponseType(typeof(NotificationDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<NotificationDto>> MarkAsRead(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var command = new MarkNotificationAsReadCommand { NotificationId = id };
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    [HttpPut("read-all")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> MarkAllAsRead(
        [FromQuery] Guid userId,
        CancellationToken cancellationToken = default)
    {
        var command = new MarkAllAsReadCommand { UserId = userId };
        await _mediator.Send(command, cancellationToken);
        return Ok(new { message = "All notifications marked as read." });
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteNotification(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var command = new DeleteNotificationCommand { NotificationId = id };
        var result = await _mediator.Send(command, cancellationToken);
        if (!result) return NotFound();
        return NoContent();
    }
}
