using AutoMapper;
using CollabTask.Notification.Application.DTOs;
using Entities = CollabTask.Notification.Domain.Entities;

namespace CollabTask.Notification.Application.Mappings;

/// <summary>
/// AutoMapper 映射配置
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Entities.Notification, NotificationDto>()
            .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Type.ToString()));
    }
}
