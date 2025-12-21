using CollabTask.Team.Application.DTOs;
using MediatR;

namespace CollabTask.Team.Application.Queries;

/// <summary>
/// 获取团队列表查询
/// </summary>
public class GetTeamsQuery : IRequest<PagedResultDto<TeamDto>>
{
    public Guid? OwnerId { get; set; }
    public Guid? UserId { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

/// <summary>
/// 分页结果 DTO
/// </summary>
public class PagedResultDto<T>
{
    public List<T> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}
