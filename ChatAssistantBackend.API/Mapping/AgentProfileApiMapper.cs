using AutoMapper;
using ChatAssistantBackend.API.V1.DTOs;
using ChatAssistantBackend.Models;

namespace ChatAssistantBackend.API.Mapping
{
    public class AgentProfileApiMapper : Profile
    {
        public AgentProfileApiMapper()
        {
            CreateMap<AgentProfile, AgentProfileDTO>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => string.IsNullOrEmpty(src.Id) ? (Guid?)null : Guid.Parse(src.Id)))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.ModelName, opt => opt.MapFrom(src => src.ModelName))
                .ForMember(dest => dest.ModelMaximumContextSize, opt => opt.MapFrom(src => src.ModelMaximumContextSize))
                .ForMember(dest => dest.ToolNames, opt => opt.MapFrom(src => src.ToolNames))
                .ForMember(dest => dest.CustomInformationNames, opt => opt.MapFrom(src => src.CustomInformationNames));

            CreateMap<CreateAgentProfileRequest, AgentProfile>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.ModelName, opt => opt.MapFrom(src => src.ModelName))
                .ForMember(dest => dest.ModelMaximumContextSize, opt => opt.MapFrom(src => src.ModelMaximumContextSize))
                .ForMember(dest => dest.ToolNames, opt => opt.MapFrom(src => src.ToolNames))
                .ForMember(dest => dest.CustomInformationNames, opt => opt.MapFrom(src => src.CustomInformationNames));

            CreateMap<UpdateAgentProfileRequest, AgentProfile>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.ModelName, opt => opt.MapFrom(src => src.ModelName))
                .ForMember(dest => dest.ModelMaximumContextSize, opt => opt.MapFrom(src => src.ModelMaximumContextSize))
                .ForMember(dest => dest.ToolNames, opt => opt.MapFrom(src => src.ToolNames))
                .ForMember(dest => dest.CustomInformationNames, opt => opt.MapFrom(src => src.CustomInformationNames));
        }
    }
}