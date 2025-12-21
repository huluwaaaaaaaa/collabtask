namespace CollabTask.Todo.Application.DTOs;

/// <summary>
/// 异步创建Todo的响应DTO
/// </summary>
public class CreateTodoResponseDto
{
    public Guid RequestId { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? StatusUrl { get; set; }
}

/// <summary>
/// Todo创建状态DTO
/// </summary>
public class TodoStatusDto
{
    public Guid RequestId { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public Guid? TodoId { get; set; }
}
