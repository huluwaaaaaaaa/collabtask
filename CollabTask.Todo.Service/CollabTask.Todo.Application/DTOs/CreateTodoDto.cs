using CollabTask.Todo.Domain.Entities;

namespace CollabTask.Todo.Application.DTOs;

/// <summary>
/// 创建 Todo 请求 DTO
/// </summary>
public class CreateTodoDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime? DueDate { get; set; }
    public Priority? Priority { get; set; }
    public List<string>? Tags { get; set; }
    public Guid? UserId { get; set; }
    public Guid? TeamId { get; set; }
}

