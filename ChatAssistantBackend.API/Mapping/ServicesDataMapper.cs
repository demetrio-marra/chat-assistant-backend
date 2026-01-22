using AutoMapper;
using ChatAssistantBackend.API.V1.DTOs;
using ChatAssistantBackend.Models;
using ChatAssistantBackend.Notifications;

namespace ChatAssistantBackend.API
{
    /// <summary>
    /// Mappings for chat messages and responses
    /// </summary>
    public class ServicesDataMapper : Profile
    {
        /// <summary>
        /// ctor
        /// </summary>
        public ServicesDataMapper()
        {
            CreateMap<ChatCreatedEventDTO, ChatCreatedNotification>()
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId))
                .ForMember(dest => dest.UserEmail, opt => opt.MapFrom(src => src.UserEmail))
                .ForMember(dest => dest.UserDisplayName, opt => opt.MapFrom(src => src.UserDisplayName))
                .ForMember(dest => dest.RoomId, opt => opt.MapFrom(src => src.RoomId));

            CreateMap<MessageSentEventDTO, ChatMessageNotification>()
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId))
                .ForMember(dest => dest.UserEmail, opt => opt.MapFrom(src => src.UserEmail))
                .ForMember(dest => dest.UserDisplayName, opt => opt.MapFrom(src => src.UserDisplayName))
                .ForMember(dest => dest.RoomId, opt => opt.MapFrom(src => src.RoomId))
                .ForMember(dest => dest.MessageText, opt => opt.MapFrom(src => src.MessageText))
                .ForMember(dest => dest.MessageId, opt => opt.MapFrom(src => src.MessageId))
                .ForMember(dest => dest.IsChatGroup, opt => opt.MapFrom(src => src.IsChatGroup));

            CreateMap<BotJoinedGroupEventDTO, BotJoinedGroupNotification>()
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId))
                .ForMember(dest => dest.UserEmail, opt => opt.MapFrom(src => src.UserEmail))
                .ForMember(dest => dest.UserDisplayName, opt => opt.MapFrom(src => src.UserDisplayName))
                .ForMember(dest => dest.RoomId, opt => opt.MapFrom(src => src.RoomId))
                .ForMember(dest => dest.GroupName, opt => opt.MapFrom(src => src.GroupName))
                .ForMember(dest => dest.BotDisplayName, opt => opt.MapFrom(src => src.BotDisplayName));

            CreateMap<ChatMessageResponse.ToolResponse, MessageSentResponseDTO.ToolResponseDTO>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Result, opt => opt.MapFrom(src => src.Result))
                .ForMember(dest => dest.ResultType, opt => opt.MapFrom(src => src.ResultType.ToString()));

            CreateMap<ChatMessageResponse, MessageSentResponseDTO>()
                .ForMember(dest => dest.ResponseText, opt => opt.MapFrom(src => src.ResponseText))
                .ForMember(dest => dest.ResponseTool, opt => opt.MapFrom(src => src.ResponseTool))
                .ForMember(dest => dest.IsSuccessfull, opt => opt.MapFrom(src => !string.IsNullOrEmpty(src.ResponseText) || src.ResponseTool != null));
        }
    }
}
