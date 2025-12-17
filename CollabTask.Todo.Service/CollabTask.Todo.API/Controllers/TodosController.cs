using CollabTask.Todo.Application.Commands;
using CollabTask.Todo.Application.DTOs;
using CollabTask.Todo.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CollabTask.Todo.API.Controllers;

/// <summary>
/// Todo 控制器
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class TodosController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<TodosController> _logger;

    public TodosController(IMediator mediator, ILogger<TodosController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// 获取 Todo 列表（支持过滤和排序）
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResultDto<TodoDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResultDto<TodoDto>>> GetTodos(
        [FromQuery] Guid? userId,
        [FromQuery] string? status,
        [FromQuery] DateTime? dueDateFrom,
        [FromQuery] DateTime? dueDateTo,
        [FromQuery] string? priority,
        [FromQuery] string? sortBy = "createdAt",
        [FromQuery] string? sortOrder = "desc",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = new GetTodosQuery
        {
            UserId = userId,
            Status = ParseStatus(status),
            DueDateFrom = dueDateFrom,
            DueDateTo = dueDateTo,
            Priority = ParsePriority(priority),
            SortBy = sortBy,
            SortOrder = sortOrder,
            Page = page,
            PageSize = pageSize
        };

        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// 根据 ID 获取 Todo
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(TodoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TodoDto>> GetTodoById(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var query = new GetTodoByIdQuery { Id = id };
        var result = await _mediator.Send(query, cancellationToken);

        if (result == null)
            return NotFound($"Todo with ID {id} not found.");

        return Ok(result);
    }

    /// <summary>
    /// 创建 Todo
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(TodoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TodoDto>> CreateTodo(
        [FromBody] CreateTodoCommand command,
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetTodoById), new { id = result.Id }, result);
    }

    /// <summary>
    /// 更新 Todo
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(TodoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TodoDto>> UpdateTodo(
        Guid id,
        [FromBody] UpdateTodoCommand command,
        CancellationToken cancellationToken = default)
    {
        command.Id = id;
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// 删除 Todo
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteTodo(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var command = new DeleteTodoCommand { Id = id };
        var result = await _mediator.Send(command, cancellationToken);

        if (!result)
            return NotFound($"Todo with ID {id} not found.");

        return NoContent();
    }

    private static Domain.Entities.TodoStatus? ParseStatus(string? status)
    {
        if (string.IsNullOrWhiteSpace(status))
            return null;

        return status.ToLower() switch
        {
            "notstarted" => Domain.Entities.TodoStatus.NotStarted,
            "inprogress" => Domain.Entities.TodoStatus.InProgress,
            "completed" => Domain.Entities.TodoStatus.Completed,
            _ => null
        };
    }

    private static Domain.Entities.Priority? ParsePriority(string? priority)
    {
        if (string.IsNullOrWhiteSpace(priority))
            return null;

        return priority.ToLower() switch
        {
            "low" => Domain.Entities.Priority.Low,
            "medium" => Domain.Entities.Priority.Medium,
            "high" => Domain.Entities.Priority.High,
            _ => null
        };
    }
}
