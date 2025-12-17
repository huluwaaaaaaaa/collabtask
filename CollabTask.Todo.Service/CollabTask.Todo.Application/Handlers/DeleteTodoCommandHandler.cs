using CollabTask.Todo.Application.Commands;
using CollabTask.Todo.Domain.Interfaces;
using MediatR;

namespace CollabTask.Todo.Application.Handlers;

/// <summary>
/// 删除 Todo 命令处理器
/// </summary>
public class DeleteTodoCommandHandler : IRequestHandler<DeleteTodoCommand, bool>
{
    private readonly ITodoRepository _repository;

    public DeleteTodoCommandHandler(ITodoRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(DeleteTodoCommand request, CancellationToken cancellationToken)
    {
        var exists = await _repository.ExistsAsync(request.Id, cancellationToken);
        if (!exists)
            return false;

        return await _repository.DeleteAsync(request.Id, cancellationToken);
    }
}
