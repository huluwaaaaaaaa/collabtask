namespace CollabTask.Todo.Domain.Events;

/// <summary>
/// Todo 创建事件
/// </summary>
public class TodoCreatedEvent
{
    public Guid TodoId { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid? UserId { get; set; }
    public Guid? TeamId { get; set; }
    public DateTime CreatedAt { get; set; }
}

