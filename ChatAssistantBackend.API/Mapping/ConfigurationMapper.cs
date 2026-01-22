using AutoMapper;
using static ChatAssistantBackend.Application.Services.ChatAssistantService;

namespace ChatAssistantBackend.API.Mapping
{
    public class ConfigurationMapper : Profile
    {
        public ConfigurationMapper()
        {
            CreateMap<ApiConfiguration, ChatAssistantConfiguration>()
                .ForMember(dest => dest.UserNotAllowedResponseMessage, opt => opt.MapFrom(src => src.UserNotAllowedResponseMessage))
                .ForMember(dest => dest.WelcomeResponseMessage, opt => opt.MapFrom(src => src.WelcomeResponseMessage))
                .ForMember(dest => dest.BotJoinedGroupMessage, opt => opt.MapFrom(src => src.BotJoinedGroupMessage));
        }
    }
}
