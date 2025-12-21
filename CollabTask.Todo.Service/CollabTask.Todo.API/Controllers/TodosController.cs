using CollabTask.Todo.Application.Commands;
using CollabTask.Todo.Application.DTOs;
using CollabTask.Todo.Application.Queries;
using CollabTask.Todo.Application.Services;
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
    private readonly IAsyncTaskService _asyncTaskService;

    public TodosController(
        IMediator mediator,
        ILogger<TodosController> logger,
        IAsyncTaskService asyncTaskService)
    {
        _mediator = mediator;
        _logger = logger;
        _asyncTaskService = asyncTaskService;
    }

    /// <summary>
    /// 获取共享的 Todo 列表（团队TODO）
    /// </summary>
    [HttpGet("shared")]
    [ProducesResponseType(typeof(PagedResultDto<TodoDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResultDto<TodoDto>>> GetSharedTodos(
        [FromQuery] Guid? teamId,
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
            TeamId = teamId,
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
    /// 获取 Todo 列表（支持过滤和排序）
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResultDto<TodoDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResultDto<TodoDto>>> GetTodos(
        [FromQuery] Guid? userId,
        [FromQuery] Guid? teamId,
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
            TeamId = teamId,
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
    /// 创建 Todo（异步，类似Java的CompletableFuture）
    /// </summary>
    /// <remarks>
    /// 此API采用异步处理模式（类似Java的CompletableFuture.supplyAsync）：
    /// 1. 立即返回202 Accepted，包含任务ID
    /// 2. Todo创建在后台线程异步处理（使用Task.Run）
    /// 3. 可以通过任务ID查询状态和结果
    /// </remarks>
    [HttpPost]
    [ProducesResponseType(typeof(CreateTodoResponseDto), StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CreateTodoResponseDto>> CreateTodo(
        [FromBody] CreateTodoCommand command,
        CancellationToken cancellationToken = default)
    {
        // 提交异步任务（类似CompletableFuture.supplyAsync）
        var taskId = await _asyncTaskService.SubmitAsync(async (ct) =>
        {
            // 在后台线程执行Todo创建
            var result = await _mediator.Send(command, ct);
            
            // 异步发送通知（不阻塞主流程）
            _ = Task.Run(async () =>
            {
                try
                {
                    await SendNotificationAsync(result, ct);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to send notification for Todo {TodoId}", result.Id);
                }
            }, ct);
            
            return result;
        }, cancellationToken);

        _logger.LogInformation(
            "CreateTodo task submitted. TaskId: {TaskId}, Name: {Name}",
            taskId, command.Name);

        // 返回202 Accepted，包含任务ID和状态查询端点
        var response = new CreateTodoResponseDto
        {
            RequestId = taskId,
            Status = "accepted",
            Message = "Todo creation task has been submitted and is being processed asynchronously.",
            StatusUrl = Url.Action(nameof(GetTodoStatus), new { taskId }) ?? $"/api/todos/status/{taskId}"
        };

        return Accepted(response);
    }

    /// <summary>
    /// 获取Todo创建任务状态
    /// </summary>
    [HttpGet("status/{taskId}")]
    [ProducesResponseType(typeof(TaskStatusDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskStatusDto>> GetTodoStatus(
        Guid taskId,
        CancellationToken cancellationToken = default)
    {
        var status = await _asyncTaskService.GetTaskStatusAsync(taskId);
        
        if (status.Status == "not_found")
        {
            return NotFound(status);
        }

        return Ok(status);
    }

    /// <summary>
    /// 获取Todo创建结果（如果完成）
    /// </summary>
    [HttpGet("result/{taskId}")]
    [ProducesResponseType(typeof(TodoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TodoDto>> GetTodoResult(
        Guid taskId,
        CancellationToken cancellationToken = default)
    {
        var status = await _asyncTaskService.GetTaskStatusAsync(taskId);
        
        if (status.Status == "not_found")
        {
            return NotFound(new { message = "Task not found", taskId });
        }

        if (status.Status == "completed")
        {
            var result = await _asyncTaskService.GetTaskResultAsync<TodoDto>(taskId);
            if (result != null)
            {
                return Ok(result);
            }
        }

        if (status.Status == "failed")
        {
            return BadRequest(new { message = status.Error, taskId });
        }

        // 任务还在进行中
        return Accepted(new { message = "Task is still processing", status = status.Status, taskId });
    }

    /// <summary>
    /// 异步发送通知（不阻塞主流程）
    /// </summary>
    private async Task SendNotificationAsync(TodoDto todo, CancellationToken cancellationToken)
    {
        try
        {
            // 这里可以调用Notification Service的API
            // 使用HttpClient异步调用，不阻塞
            _logger.LogInformation(
                "Sending notification for Todo {TodoId} to user {UserId}",
                todo.Id, todo.UserId);
            
            // TODO: 实现实际的HTTP调用到Notification Service
            // 使用Task.Run确保不阻塞
            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending notification for Todo {TodoId}", todo.Id);
        }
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
