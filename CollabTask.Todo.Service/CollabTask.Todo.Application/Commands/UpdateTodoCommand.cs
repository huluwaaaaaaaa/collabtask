using CollabTask.Todo.Application.DTOs;
using CollabTask.Todo.Domain.Entities;
using MediatR;

namespace CollabTask.Todo.Application.Commands;

/// <summary>
/// 更新 Todo 命令
/// </summary>
public class UpdateTodoCommand : IRequest<TodoDto>
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public DateTime? DueDate { get; set; }
    public TodoStatus? Status { get; set; }
    public Priority? Priority { get; set; }
    public List<string>? Tags { get; set; }
}

