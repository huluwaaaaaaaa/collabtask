using CollabTask.Todo.Domain.Entities;

namespace CollabTask.Todo.Domain.Events;

/// <summary>
/// Todo 更新事件
/// </summary>
public class TodoUpdatedEvent
{
    public Guid TodoId { get; set; }
    public string Name { get; set; } = string.Empty;
    public TodoStatus Status { get; set; }
    public Guid? UserId { get; set; }
    public DateTime UpdatedAt { get; set; }
}

