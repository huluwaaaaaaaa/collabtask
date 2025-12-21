using CollabTask.Todo.Application.DTOs;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;

namespace CollabTask.Todo.Application.Services;

/// <summary>
/// 异步任务服务实现（类似Java的CompletableFuture）
/// </summary>
public class AsyncTaskService : IAsyncTaskService
{
    private readonly ConcurrentDictionary<Guid, TaskInfo> _tasks = new();
    private readonly ILogger<AsyncTaskService> _logger;

    public AsyncTaskService(ILogger<AsyncTaskService> logger)
    {
        _logger = logger;
    }

    public Task<Guid> SubmitAsync<TResult>(
        Func<CancellationToken, Task<TResult>> task,
        CancellationToken cancellationToken = default)
    {
        var taskId = Guid.NewGuid();
        var taskCompletionSource = new TaskCompletionSource<TResult>();

        var taskInfo = new TaskInfo
        {
            TaskId = taskId,
            Status = "pending",
            CreatedAt = DateTime.UtcNow,
            CompletionSource = taskCompletionSource
        };

        _tasks[taskId] = taskInfo;

        // 使用Task.Run在后台线程执行任务（类似CompletableFuture.supplyAsync）
        _ = Task.Run(async () =>
        {
            try
            {
                taskInfo.Status = "running";
                taskInfo.StartedAt = DateTime.UtcNow;

                _logger.LogInformation("Task {TaskId} started", taskId);

                var result = await task(cancellationToken);

                taskInfo.Status = "completed";
                taskInfo.CompletedAt = DateTime.UtcNow;
                taskInfo.Result = result;

                taskCompletionSource.SetResult(result);

                _logger.LogInformation("Task {TaskId} completed successfully", taskId);
            }
            catch (Exception ex)
            {
                taskInfo.Status = "failed";
                taskInfo.CompletedAt = DateTime.UtcNow;
                taskInfo.Error = ex.Message;

                taskCompletionSource.SetException(ex);

                _logger.LogError(ex, "Task {TaskId} failed", taskId);
            }
        }, cancellationToken);

        return Task.FromResult(taskId);
    }

    public Task<TaskStatusDto> GetTaskStatusAsync(Guid taskId)
    {
        if (!_tasks.TryGetValue(taskId, out var taskInfo))
        {
            return Task.FromResult(new TaskStatusDto
            {
                TaskId = taskId,
                Status = "not_found",
                Message = "Task not found"
            });
        }

        var statusDto = new TaskStatusDto
        {
            TaskId = taskId,
            Status = taskInfo.Status,
            CreatedAt = taskInfo.CreatedAt,
            StartedAt = taskInfo.StartedAt,
            CompletedAt = taskInfo.CompletedAt,
            Error = taskInfo.Error
        };

        return Task.FromResult(statusDto);
    }

    public async Task<TResult?> GetTaskResultAsync<TResult>(Guid taskId)
    {
        if (!_tasks.TryGetValue(taskId, out var taskInfo))
        {
            return default;
        }

        if (taskInfo.CompletionSource is TaskCompletionSource<TResult> tcs)
        {
            try
            {
                return await tcs.Task;
            }
            catch
            {
                return default;
            }
        }

        return default;
    }

    private class TaskInfo
    {
        public Guid TaskId { get; set; }
        public string Status { get; set; } = "pending";
        public DateTime CreatedAt { get; set; }
        public DateTime? StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public object? Result { get; set; }
        public string? Error { get; set; }
        public object? CompletionSource { get; set; }
    }
}
