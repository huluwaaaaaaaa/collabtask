using CollabTask.Todo.Application.DTOs;

namespace CollabTask.Todo.Application.Services;

/// <summary>
/// 异步任务服务接口（类似Java的CompletableFuture）
/// </summary>
public interface IAsyncTaskService
{
    /// <summary>
    /// 提交异步任务并返回任务ID
    /// </summary>
    Task<Guid> SubmitAsync<TResult>(Func<CancellationToken, Task<TResult>> task, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取任务状态
    /// </summary>
    Task<TaskStatusDto> GetTaskStatusAsync(Guid taskId);

    /// <summary>
    /// 获取任务结果（如果完成）
    /// </summary>
    Task<TResult?> GetTaskResultAsync<TResult>(Guid taskId);
}
