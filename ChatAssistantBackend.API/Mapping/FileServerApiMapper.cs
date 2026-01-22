using AutoMapper;
using ChatAssistantBackend.API.V1.DTOs;
using ChatAssistantBackend.Models;

namespace ChatAssistantBackend.API.Mapping
{
    public class FileServerApiMapper : Profile
    {
        public FileServerApiMapper()
        {
            CreateMap<FileMetadata, FileMetadataDTO>()
                .ReverseMap();
        }
    }
}
