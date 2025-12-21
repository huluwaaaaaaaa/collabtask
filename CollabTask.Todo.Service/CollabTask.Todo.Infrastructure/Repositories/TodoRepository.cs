using CollabTask.Todo.Domain.Interfaces;
using CollabTask.Todo.Infrastructure.Data;
using Entities = CollabTask.Todo.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CollabTask.Todo.Infrastructure.Repositories;

/// <summary>
/// Todo 仓储实现
/// </summary>
public class TodoRepository : ITodoRepository
{
    private readonly TodoDbContext _context;

    public TodoRepository(TodoDbContext context)
    {
        _context = context;
    }

    public async Task<Entities.Todo?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Todos
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    public async Task<List<Entities.Todo>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.Todos
            .AsNoTracking()
            .Where(t => t.UserId == userId)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Entities.Todo>> GetTodosAsync(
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
        CancellationToken cancellationToken = default)
    {
        var query = _context.Todos.AsNoTracking().AsQueryable();

        // 过滤
        if (userId.HasValue)
            query = query.Where(t => t.UserId == userId.Value);

        if (teamId.HasValue)
            query = query.Where(t => t.TeamId == teamId.Value);

        if (status.HasValue)
            query = query.Where(t => t.Status == status.Value);

        if (dueDateFrom.HasValue)
            query = query.Where(t => t.DueDate.HasValue && t.DueDate.Value >= dueDateFrom.Value);

        if (dueDateTo.HasValue)
            query = query.Where(t => t.DueDate.HasValue && t.DueDate.Value <= dueDateTo.Value);

        if (priority.HasValue)
            query = query.Where(t => t.Priority == priority.Value);

        // 排序
        sortBy = sortBy?.ToLower() ?? "createdAt";
        sortOrder = sortOrder?.ToLower() ?? "desc";

        query = sortBy switch
        {
            "name" => sortOrder == "asc" 
                ? query.OrderBy(t => t.Name) 
                : query.OrderByDescending(t => t.Name),
            "duedate" => sortOrder == "asc"
                ? query.OrderBy(t => t.DueDate ?? DateTime.MaxValue)
                : query.OrderByDescending(t => t.DueDate ?? DateTime.MinValue),
            "status" => sortOrder == "asc"
                ? query.OrderBy(t => t.Status)
                : query.OrderByDescending(t => t.Status),
            _ => sortOrder == "asc"
                ? query.OrderBy(t => t.CreatedAt)
                : query.OrderByDescending(t => t.CreatedAt)
        };

        // 分页
        var skip = (page - 1) * pageSize;
        return await query
            .Skip(skip)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> GetCountAsync(
        Guid? userId = null,
        Guid? teamId = null,
        Entities.TodoStatus? status = null,
        DateTime? dueDateFrom = null,
        DateTime? dueDateTo = null,
        Entities.Priority? priority = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Todos.AsNoTracking().AsQueryable();

        if (userId.HasValue)
            query = query.Where(t => t.UserId == userId.Value);

        if (teamId.HasValue)
            query = query.Where(t => t.TeamId == teamId.Value);

        if (status.HasValue)
            query = query.Where(t => t.Status == status.Value);

        if (dueDateFrom.HasValue)
            query = query.Where(t => t.DueDate.HasValue && t.DueDate.Value >= dueDateFrom.Value);

        if (dueDateTo.HasValue)
            query = query.Where(t => t.DueDate.HasValue && t.DueDate.Value <= dueDateTo.Value);

        if (priority.HasValue)
            query = query.Where(t => t.Priority == priority.Value);

        return await query.CountAsync(cancellationToken);
    }

    public async Task<Entities.Todo> CreateAsync(Entities.Todo todo, CancellationToken cancellationToken = default)
    {
        todo.CreatedAt = DateTime.UtcNow;
        todo.UpdatedAt = DateTime.UtcNow;

        _context.Todos.Add(todo);
        await _context.SaveChangesAsync(cancellationToken);
        return todo;
    }

    public async Task<Entities.Todo> UpdateAsync(Entities.Todo todo, CancellationToken cancellationToken = default)
    {
        todo.UpdatedAt = DateTime.UtcNow;

        _context.Todos.Update(todo);
        await _context.SaveChangesAsync(cancellationToken);
        return todo;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var todo = await _context.Todos.FindAsync(new object[] { id }, cancellationToken);
        if (todo == null)
            return false;

        _context.Todos.Remove(todo);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Todos
            .AnyAsync(t => t.Id == id, cancellationToken);
    }
}
