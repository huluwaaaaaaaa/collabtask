using CollabTask.Todo.Application.DTOs;
using MediatR;

namespace CollabTask.Todo.Application.Queries;

/// <summary>
/// 根据 ID 获取 Todo 查询
/// </summary>
public class GetTodoByIdQuery : IRequest<TodoDto?>
{
    public Guid Id { get; set; }
}

