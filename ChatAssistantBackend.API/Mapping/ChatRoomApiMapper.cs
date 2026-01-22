using AutoMapper;
using ChatAssistantBackend.API.V1.DTOs;
using ChatAssistantBackend.Models;

namespace ChatAssistantBackend.API.Mapping
{
    public class ChatRoomApiMapper : Profile
    {
        public ChatRoomApiMapper()
        {
            CreateMap<ChatRoom, ChatRoomDTO>()
            .ForMember(dest => dest.RoomId, opt => opt.MapFrom(src => src.RoomId))
            .ForMember(dest => dest.IsChatGroup, opt => opt.MapFrom(src => src.IsChatGroup))
            .ForMember(dest => dest.ChatGroupName, opt => opt.MapFrom(src => src.ChatGroupName))
            .ForMember(dest => dest.ChatPersonName, opt => opt.MapFrom(src => src.ChatPersonName))
            .ForMember(dest => dest.ChatPersonEmail, opt => opt.MapFrom(src => src.ChatPersonEmail))
            .ForMember(dest => dest.AgentProfiles, opt => opt.MapFrom(src => src.AgentProfiles))
            .ForMember(dest => dest.AgentId, opt => opt.MapFrom(src => src.AgentId));

            CreateMap<CreateChatRoomRequest, ChatRoom>()
            .ForMember(dest => dest.RoomId, opt => opt.MapFrom(src => src.RoomId))
            .ForMember(dest => dest.IsChatGroup, opt => opt.MapFrom(src => src.IsChatGroup))
            .ForMember(dest => dest.ChatGroupName, opt => opt.MapFrom(src => src.ChatGroupName))
            .ForMember(dest => dest.ChatPersonName, opt => opt.MapFrom(src => src.ChatPersonName))
            .ForMember(dest => dest.ChatPersonEmail, opt => opt.MapFrom(src => src.ChatPersonEmail))
            .ForMember(dest => dest.AgentProfiles, opt => opt.MapFrom(src => src.AgentProfiles))
            .ForMember(dest => dest.AgentId, opt => opt.MapFrom(src => src.AgentId));

            CreateMap<UpdateChatRoomRequest, ChatRoom>()
            .ForMember(dest => dest.RoomId, opt => opt.Ignore())
            .ForMember(dest => dest.IsChatGroup, opt => opt.MapFrom(src => src.IsChatGroup))
            .ForMember(dest => dest.ChatGroupName, opt => opt.MapFrom(src => src.ChatGroupName))
            .ForMember(dest => dest.ChatPersonName, opt => opt.MapFrom(src => src.ChatPersonName))
            .ForMember(dest => dest.ChatPersonEmail, opt => opt.MapFrom(src => src.ChatPersonEmail))
            .ForMember(dest => dest.AgentProfiles, opt => opt.MapFrom(src => src.AgentProfiles))
            .ForMember(dest => dest.AgentId, opt => opt.MapFrom(src => src.AgentId));
        }
    }
}