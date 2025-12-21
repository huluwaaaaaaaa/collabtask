using AutoMapper;
using CollabTask.Todo.Application.DTOs;
using CollabTask.Todo.Application.Queries;
using CollabTask.Todo.Domain.Interfaces;
using MediatR;

namespace CollabTask.Todo.Application.Handlers;

/// <summary>
/// 获取 Todo 列表查询处理器
/// </summary>
public class GetTodosQueryHandler : IRequestHandler<GetTodosQuery, PagedResultDto<TodoDto>>
{
    private readonly ITodoRepository _repository;
    private readonly IMapper _mapper;

    public GetTodosQueryHandler(ITodoRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<PagedResultDto<TodoDto>> Handle(GetTodosQuery request, CancellationToken cancellationToken)
    {
        var todos = await _repository.GetTodosAsync(
            userId: request.UserId,
            teamId: request.TeamId,
            status: request.Status,
            dueDateFrom: request.DueDateFrom,
            dueDateTo: request.DueDateTo,
            priority: request.Priority,
            sortBy: request.SortBy,
            sortOrder: request.SortOrder,
            page: request.Page,
            pageSize: request.PageSize,
            cancellationToken: cancellationToken);

        var totalCount = await _repository.GetCountAsync(
            userId: request.UserId,
            teamId: request.TeamId,
            status: request.Status,
            dueDateFrom: request.DueDateFrom,
            dueDateTo: request.DueDateTo,
            priority: request.Priority,
            cancellationToken: cancellationToken);

        return new PagedResultDto<TodoDto>
        {
            Items = _mapper.Map<List<TodoDto>>(todos),
            TotalCount = totalCount,
            Page = request.Page,
            PageSize = request.PageSize
        };
    }
}
