using AutoMapper;
using CollabTask.Todo.Application.Commands;
using CollabTask.Todo.Application.DTOs;
using CollabTask.Todo.Domain.Entities;

namespace CollabTask.Todo.Application.Mappings;

/// <summary>
/// AutoMapper 配置
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Domain.Entities.Todo, TodoDto>();
        CreateMap<CreateTodoCommand, Domain.Entities.Todo>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => TodoStatus.NotStarted))
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());
    }
}
