using AutoMapper;
using ChatAssistantBackend.Infrastructure.Entities;
using ChatAssistantBackend.Models;

namespace ChatAssistantBackend.Infrastructure.Mapping.Persistence
{
    public class ChatRoomMappingProfile : Profile
    {
        public ChatRoomMappingProfile()
        {
            CreateMap<ChatRoomEntity, ChatRoom>()
            .ForMember(dest => dest.RoomId, opt => opt.MapFrom(src => src.RoomId))
            .ForMember(dest => dest.IsChatGroup, opt => opt.MapFrom(src => src.IsChatGroup))
            .ForMember(dest => dest.ChatGroupName, opt => opt.MapFrom(src => src.ChatGroupName))
            .ForMember(dest => dest.ChatPersonName, opt => opt.MapFrom(src => src.ChatPersonName))
            .ForMember(dest => dest.ChatPersonEmail, opt => opt.MapFrom(src => src.ChatPersonEmail))
            .ForMember(dest => dest.AgentProfiles, opt => opt.MapFrom(src => src.AgentProfiles))
            .ForMember(dest => dest.AgentId, opt => opt.MapFrom(src => src.AgentId));

            CreateMap<ChatRoom, ChatRoomEntity>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.RoomId, opt => opt.MapFrom(src => src.RoomId))
            .ForMember(dest => dest.IsChatGroup, opt => opt.MapFrom(src => src.IsChatGroup))
            .ForMember(dest => dest.ChatGroupName, opt => opt.MapFrom(src => src.ChatGroupName))
            .ForMember(dest => dest.ChatPersonName, opt => opt.MapFrom(src => src.ChatPersonName))
            .ForMember(dest => dest.ChatPersonEmail, opt => opt.MapFrom(src => src.ChatPersonEmail))
            .ForMember(dest => dest.AgentProfiles, opt => opt.MapFrom(src => src.AgentProfiles))
            .ForMember(dest => dest.AgentId, opt => opt.MapFrom(src => src.AgentId))
            .ForMember(dest => dest.WhenCreated, opt => opt.Ignore())
            .ForMember(dest => dest.WhenUpdated, opt => opt.Ignore());
        }
    }
}