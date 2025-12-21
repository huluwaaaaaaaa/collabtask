using CollabTask.Todo.Application.DTOs;
using CollabTask.Todo.Domain.Entities;
using MediatR;

namespace CollabTask.Todo.Application.Queries;

/// <summary>
/// 获取 Todo 列表查询（支持过滤和排序）
/// </summary>
public class GetTodosQuery : IRequest<PagedResultDto<TodoDto>>
{
    public Guid? UserId { get; set; }
    public Guid? TeamId { get; set; }
    public TodoStatus? Status { get; set; }
    public DateTime? DueDateFrom { get; set; }
    public DateTime? DueDateTo { get; set; }
    public Priority? Priority { get; set; }
    public string? SortBy { get; set; } = "createdAt"; // name, dueDate, status, createdAt
    public string? SortOrder { get; set; } = "desc"; // asc, desc
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

