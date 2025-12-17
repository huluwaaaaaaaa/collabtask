using CollabTask.Todo.Domain.Entities;

namespace CollabTask.Todo.Application.DTOs;

/// <summary>
/// 更新 Todo 请求 DTO
/// </summary>
public class UpdateTodoDto
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public DateTime? DueDate { get; set; }
    public TodoStatus? Status { get; set; }
    public Priority? Priority { get; set; }
    public List<string>? Tags { get; set; }
}

