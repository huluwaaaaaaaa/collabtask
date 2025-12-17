using AutoMapper;
using CollabTask.Todo.Application.DTOs;
using CollabTask.Todo.Application.Queries;
using CollabTask.Todo.Domain.Interfaces;
using MediatR;

namespace CollabTask.Todo.Application.Handlers;

/// <summary>
/// 根据 ID 获取 Todo 查询处理器
/// </summary>
public class GetTodoByIdQueryHandler : IRequestHandler<GetTodoByIdQuery, TodoDto?>
{
    private readonly ITodoRepository _repository;
    private readonly IMapper _mapper;

    public GetTodoByIdQueryHandler(ITodoRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<TodoDto?> Handle(GetTodoByIdQuery request, CancellationToken cancellationToken)
    {
        var todo = await _repository.GetByIdAsync(request.Id, cancellationToken);
        return todo == null ? null : _mapper.Map<TodoDto>(todo);
    }
}
