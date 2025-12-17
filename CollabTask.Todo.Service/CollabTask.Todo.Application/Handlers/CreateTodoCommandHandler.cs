using AutoMapper;
using CollabTask.Todo.Application.Commands;
using CollabTask.Todo.Application.DTOs;
using CollabTask.Todo.Domain.Entities;
using CollabTask.Todo.Domain.Interfaces;
using MediatR;

namespace CollabTask.Todo.Application.Handlers;

/// <summary>
/// 创建 Todo 命令处理器
/// </summary>
public class CreateTodoCommandHandler : IRequestHandler<CreateTodoCommand, TodoDto>
{
    private readonly ITodoRepository _repository;
    private readonly IMapper _mapper;

    public CreateTodoCommandHandler(ITodoRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<TodoDto> Handle(CreateTodoCommand request, CancellationToken cancellationToken)
    {
        var todo = Domain.Entities.Todo.Create(
            name: request.Name,
            description: request.Description,
            dueDate: request.DueDate,
            priority: request.Priority,
            tags: request.Tags,
            userId: request.UserId,
            teamId: request.TeamId);

        var createdTodo = await _repository.CreateAsync(todo, cancellationToken);
        return _mapper.Map<TodoDto>(createdTodo);
    }
}
