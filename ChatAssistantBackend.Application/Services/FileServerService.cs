using ChatAssistantBackend.Application.Exceptions;
using ChatAssistantBackend.Application.Repositories;
using ChatAssistantBackend.Exceptions;
using ChatAssistantBackend.Models;
using ChatAssistantBackend.Services;
using Microsoft.Extensions.Logging;

namespace ChatAssistantBackend.Application.Services
{
    public class FileServerService : IFileServerService
    {
        private readonly ILogger<FileServerService> _logger;
        private readonly IFileRepository _repository;

        public FileServerService(
            ILogger<FileServerService> logger,
            IFileRepository repository)
        {
            _logger = logger;
            _repository = repository;
        }

        public async Task<FileMetadata> UploadFileAsync(
            string fileName,
            string contentType,
            Stream fileContent,
            Dictionary<string, string>? metadata = null)
        {
            // Validate inputs
            if (string.IsNullOrWhiteSpace(fileName))
            {
                throw new ValidationException("FileMetadata", "FileName cannot be null or empty");
            }

            if (string.IsNullOrWhiteSpace(contentType))
            {
                throw new ValidationException("FileMetadata", "ContentType cannot be null or empty");
            }

            if (fileContent == null || !fileContent.CanRead)
            {
                throw new ValidationException("FileMetadata", "FileContent must be a readable stream");
            }

            // Extract file extension
            var fileExtension = Path.GetExtension(fileName);
            if (string.IsNullOrWhiteSpace(fileExtension))
            {
                throw new ValidationException("FileMetadata", "FileName must have a valid extension");
            }

            // Get file size
            long fileSize = 0;
            if (fileContent.CanSeek)
            {
                fileSize = fileContent.Length;
            }

            // Create metadata object
            var fileMetadata = new FileMetadata
            {
                FileName = fileName,
                FileExtension = fileExtension,
                ContentType = contentType,
                FileSizeBytes = fileSize,
                UploadedAt = DateTime.UtcNow,
                Metadata = metadata ?? new Dictionary<string, string>()
            };

            var savedMetadata = await _repository.SaveFileAsync(fileMetadata, fileContent);
            
            _logger.LogInformation("File uploaded successfully with Id: {id}, FileName: {fileName}, Size: {size} bytes",
                savedMetadata.Id, fileName, fileSize);

            return savedMetadata;
        }

        public async Task<(Stream FileStream, string ContentType, string FileName)?> DownloadFileAsync(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ValidationException("FileMetadata", "Id cannot be null or empty");
            }

            var metadata = await _repository.GetFileMetadataAsync(id);
            if (metadata == null)
            {
                _logger.LogInformation("File not found with Id: {id}", id);
                return null;
            }

            var fileStream = await _repository.GetFileContentAsync(id);
            if (fileStream == null)
            {
                _logger.LogInformation("File content not found for Id: {id}", id);
                return null;
            }

            _logger.LogInformation("File downloaded successfully with Id: {id}", id);

            return (fileStream, metadata.ContentType, metadata.FileName);
        }

        public async Task<FileMetadata?> GetMetadataByIdAsync(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ValidationException("FileMetadata", "Id cannot be null or empty");
            }

            var metadata = await _repository.GetFileMetadataAsync(id);

            if (metadata != null)
            {
                _logger.LogInformation("File metadata retrieved successfully with Id: {id}", id);
            }
            else
            {
                _logger.LogInformation("File metadata not found with Id: {id}", id);
            }

            return metadata;
        }

        public async Task<bool> FileExistsAsync(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ValidationException("FileMetadata", "Id cannot be null or empty");
            }

            var exists = await _repository.FileExistsAsync(id);
            
            _logger.LogInformation("File existence check for Id {id}: {exists}", id, exists);
            
            return exists;
        }

        public async Task<bool> DeleteFileAsync(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ValidationException("FileMetadata", "Id cannot be null or empty");
            }

            var deleted = await _repository.DeleteFileAsync(id);

            if (deleted)
            {
                _logger.LogInformation("File deleted successfully with Id: {id}", id);
            }
            else
            {
                _logger.LogInformation("File not found for deletion with Id: {id}", id);
            }

            return deleted;
        }

        public async Task<long> CleanupOldFilesAsync(int maxAgeMinutes)
        {
            if (maxAgeMinutes <= 0)
            {
                throw new ValidationException("FileCleanup", "MaxAgeMinutes must be greater than 0");
            }

            var cutoffDate = DateTime.UtcNow.AddMinutes(-maxAgeMinutes);
            var deletedCount = await _repository.DeleteFilesOlderThanAsync(cutoffDate);

            _logger.LogInformation("File cleanup completed: deleted {count} files older than {minutes} minutes (before {date})",
                deletedCount, maxAgeMinutes, cutoffDate);

            return deletedCount;
        }
    }
}
