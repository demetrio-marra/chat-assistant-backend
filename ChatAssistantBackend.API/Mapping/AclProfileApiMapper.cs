using AutoMapper;
using ChatAssistantBackend.API.V1.DTOs;
using ChatAssistantBackend.Models;

namespace ChatAssistantBackend.API.Mapping
{
    /// <summary>
    /// Maps between <see cref="AclModel"/> and <see cref="AclDTO"/> objects.
    /// </summary>
    public class AclProfileApiMapper : Profile
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AclProfileApiMapper"/> class.
        /// </summary>
        public AclProfileApiMapper()
        {
            CreateMap<AclDataDetail, AclDataDetailDTO>()
                .ForMember(dest => dest.AclJson, opt => opt.MapFrom(src => src.AclJson));

            CreateMap<AclModel, AclDTO>()
                .ForMember(dest => dest.CanAccessChatAssistant, opt => opt.MapFrom(src => src.CanAccessChatAssistant))
                .ForMember(dest => dest.UserProfiles, opt => opt.MapFrom(src => src.UserProfiles))
                .ForMember(dest => dest.AclDataDetail, opt => opt.MapFrom(src => src.AclDataDetail));
        }
    }
}