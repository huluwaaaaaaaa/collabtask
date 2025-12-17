namespace CollabTask.Todo.Domain.Entities;

/// <summary>
/// Todo 实体
/// </summary>
public class Todo
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime? DueDate { get; set; }
    public TodoStatus Status { get; set; } = TodoStatus.NotStarted;
    public Priority? Priority { get; set; }
    public List<string> Tags { get; set; } = new();
    public Guid? UserId { get; set; }
    public Guid? TeamId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// 创建 Todo
    /// </summary>
    public static Todo Create(
        string name,
        string? description = null,
        DateTime? dueDate = null,
        Priority? priority = null,
        List<string>? tags = null,
        Guid? userId = null,
        Guid? teamId = null)
    {
        var todo = new Todo
        {
            Id = Guid.NewGuid(),
            Name = name,
            Description = description,
            DueDate = dueDate,
            Status = TodoStatus.NotStarted,
            Priority = priority,
            Tags = tags ?? new List<string>(),
            UserId = userId,
            TeamId = teamId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        return todo;
    }

    /// <summary>
    /// 更新 Todo
    /// </summary>
    public void Update(
        string? name = null,
        string? description = null,
        DateTime? dueDate = null,
        TodoStatus? status = null,
        Priority? priority = null,
        List<string>? tags = null)
    {
        if (!string.IsNullOrWhiteSpace(name))
            Name = name;

        if (description != null)
            Description = description;

        if (dueDate.HasValue)
            DueDate = dueDate;

        if (status.HasValue)
            Status = status.Value;

        if (priority.HasValue)
            Priority = priority;

        if (tags != null)
            Tags = tags;

        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 标记为完成
    /// </summary>
    public void MarkAsCompleted()
    {
        Status = TodoStatus.Completed;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 标记为进行中
    /// </summary>
    public void MarkAsInProgress()
    {
        Status = TodoStatus.InProgress;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 标记为未开始
    /// </summary>
    public void MarkAsNotStarted()
    {
        Status = TodoStatus.NotStarted;
        UpdatedAt = DateTime.UtcNow;
    }
}

