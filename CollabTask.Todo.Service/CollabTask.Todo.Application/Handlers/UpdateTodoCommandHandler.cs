using AutoMapper;
using CollabTask.Todo.Application.Commands;
using CollabTask.Todo.Application.DTOs;
using CollabTask.Todo.Domain.Interfaces;
using MediatR;

namespace CollabTask.Todo.Application.Handlers;

/// <summary>
/// 更新 Todo 命令处理器
/// </summary>
public class UpdateTodoCommandHandler : IRequestHandler<UpdateTodoCommand, TodoDto>
{
    private readonly ITodoRepository _repository;
    private readonly IMapper _mapper;

    public UpdateTodoCommandHandler(ITodoRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<TodoDto> Handle(UpdateTodoCommand request, CancellationToken cancellationToken)
    {
        var todo = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (todo == null)
            throw new KeyNotFoundException($"Todo with ID {request.Id} not found.");

        todo.Update(
            name: request.Name,
            description: request.Description,
            dueDate: request.DueDate,
            status: request.Status,
            priority: request.Priority,
            tags: request.Tags);

        var updatedTodo = await _repository.UpdateAsync(todo, cancellationToken);
        return _mapper.Map<TodoDto>(updatedTodo);
    }
}
