using AutoMapper;
using CollabTask.Team.Application.DTOs;
using Entities = CollabTask.Team.Domain.Entities;

namespace CollabTask.Team.Application.Mappings;

/// <summary>
/// AutoMapper 映射配置
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Entities.Team, TeamDto>()
            .ForMember(dest => dest.Members, opt => opt.MapFrom(src => src.Members));

        CreateMap<Entities.TeamMember, TeamMemberDto>()
            .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role.ToString()));
    }
}
