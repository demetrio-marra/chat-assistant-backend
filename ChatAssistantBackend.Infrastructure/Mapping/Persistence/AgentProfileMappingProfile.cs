using AutoMapper;
using ChatAssistantBackend.Infrastructure.Entities;
using ChatAssistantBackend.Models;

namespace ChatAssistantBackend.Infrastructure.Mapping.Persistence
{
    public class AgentProfileMappingProfile : Profile
    {
        public AgentProfileMappingProfile()
        {
            CreateMap<AgentProfileEntity, AgentProfile>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id.ToString()))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.ModelName, opt => opt.MapFrom(src => src.ModelName))
                .ForMember(dest => dest.ModelMaximumContextSize, opt => opt.MapFrom(src => src.ModelMaximumContextSize))
                .ForMember(dest => dest.ToolNames, opt => opt.MapFrom(src => src.ToolNames))
                .ForMember(dest => dest.CustomInformationNames, opt => opt.MapFrom(src => src.CustomInformationNames));

            CreateMap<AgentProfile, AgentProfileEntity>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => string.IsNullOrEmpty(src.Id) ? Guid.NewGuid() : Guid.Parse(src.Id)))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.ModelName, opt => opt.MapFrom(src => src.ModelName))
                .ForMember(dest => dest.ModelMaximumContextSize, opt => opt.MapFrom(src => src.ModelMaximumContextSize))
                .ForMember(dest => dest.ToolNames, opt => opt.MapFrom(src => src.ToolNames))
                .ForMember(dest => dest.CustomInformationNames, opt => opt.MapFrom(src => src.CustomInformationNames));
        }
    }
}