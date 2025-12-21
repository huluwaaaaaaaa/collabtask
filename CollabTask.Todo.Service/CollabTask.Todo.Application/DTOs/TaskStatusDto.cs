namespace CollabTask.Todo.Application.DTOs;

/// <summary>
/// 任务状态DTO
/// </summary>
public class TaskStatusDto
{
    public Guid TaskId { get; set; }
    public string Status { get; set; } = string.Empty; // pending, running, completed, failed, not_found
    public DateTime CreatedAt { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? Error { get; set; }
    public string? Message { get; set; }
}
