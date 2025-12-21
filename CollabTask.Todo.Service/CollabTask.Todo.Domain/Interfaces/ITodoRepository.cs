using Entities = CollabTask.Todo.Domain.Entities;

namespace CollabTask.Todo.Domain.Interfaces;

/// <summary>
/// Todo 仓储接口
/// </summary>
public interface ITodoRepository
{
    Task<Entities.Todo?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<Entities.Todo>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<List<Entities.Todo>> GetTodosAsync(
        Guid? userId = null,
        Guid? teamId = null,
        Entities.TodoStatus? status = null,
        DateTime? dueDateFrom = null,
        DateTime? dueDateTo = null,
        Entities.Priority? priority = null,
        string? sortBy = null,
        string? sortOrder = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);
    Task<int> GetCountAsync(
        Guid? userId = null,
        Guid? teamId = null,
        Entities.TodoStatus? status = null,
        DateTime? dueDateFrom = null,
        DateTime? dueDateTo = null,
        Entities.Priority? priority = null,
        CancellationToken cancellationToken = default);
    Task<Entities.Todo> CreateAsync(Entities.Todo todo, CancellationToken cancellationToken = default);
    Task<Entities.Todo> UpdateAsync(Entities.Todo todo, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}
