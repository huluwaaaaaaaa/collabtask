namespace CollabTask.Todo.Domain.Entities;

/// <summary>
/// Todo 状态枚举
/// </summary>
public enum TodoStatus
{
    /// <summary>
    /// 未开始
    /// </summary>
    NotStarted = 0,

    /// <summary>
    /// 进行中
    /// </summary>
    InProgress = 1,

    /// <summary>
    /// 已完成
    /// </summary>
    Completed = 2
}

