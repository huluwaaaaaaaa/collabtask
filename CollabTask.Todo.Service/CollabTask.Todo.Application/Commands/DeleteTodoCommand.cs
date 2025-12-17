using MediatR;

namespace CollabTask.Todo.Application.Commands;

/// <summary>
/// 删除 Todo 命令
/// </summary>
public class DeleteTodoCommand : IRequest<bool>
{
    public Guid Id { get; set; }
}

