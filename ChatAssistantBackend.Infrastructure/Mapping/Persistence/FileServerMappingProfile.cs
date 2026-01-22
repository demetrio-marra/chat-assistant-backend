using AutoMapper;
using ChatAssistantBackend.Infrastructure.Entities;
using ChatAssistantBackend.Models;

namespace ChatAssistantBackend.Infrastructure.Mapping.Persistence
{
    public class FileServerMappingProfile : Profile
    {
        public FileServerMappingProfile()
        {
            CreateMap<FileMetadata, FileEntity>()
                .ForMember(dest => dest.FileContent, opt => opt.Ignore())
                .ReverseMap();
        }
    }
}
