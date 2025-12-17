namespace CollabTask.Todo.Domain.Events;

/// <summary>
/// Todo 删除事件
/// </summary>
public class TodoDeletedEvent
{
    public Guid TodoId { get; set; }
    public Guid? UserId { get; set; }
    public DateTime DeletedAt { get; set; }
}

