using CollabTask.Todo.Application.DTOs;
using MediatR;

namespace CollabTask.Todo.Application.Commands;

/// <summary>
/// 创建 Todo 命令
/// </summary>
public class CreateTodoCommand : IRequest<TodoDto>
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime? DueDate { get; set; }
    public Domain.Entities.Priority? Priority { get; set; }
    public List<string>? Tags { get; set; }
    public Guid? UserId { get; set; }
    public Guid? TeamId { get; set; }
}

