using ChatAssistantBackend.Models;

namespace ChatAssistantBackend.Services
{
    /// <summary>
    /// Interface for file server operations
    /// </summary>
    public interface IFileServerService
    {
        /// <summary>
        /// Upload a file with its metadata
        /// </summary>
        /// <param name="fileName">Original file name</param>
        /// <param name="contentType">MIME type of the file</param>
        /// <param name="fileContent">File content as stream</param>
        /// <param name="metadata">Generic metadata dictionary</param>
        /// <returns>File metadata with generated ID</returns>
        Task<FileMetadata> UploadFileAsync(string fileName, string contentType, Stream fileContent, Dictionary<string, string>? metadata = null);

        /// <summary>
        /// Download a file by its ID
        /// </summary>
        /// <param name="id">File identifier (MongoDB ObjectId)</param>
        /// <returns>Tuple containing file stream and content type, or null if not found</returns>
        Task<(Stream FileStream, string ContentType, string FileName)?> DownloadFileAsync(string id);

        /// <summary>
        /// Get metadata for a file by its ID
        /// </summary>
        /// <param name="id">File identifier (MongoDB ObjectId)</param>
        /// <returns>File metadata, or null if not found</returns>
        Task<FileMetadata?> GetMetadataByIdAsync(string id);

        /// <summary>
        /// Check if a file exists
        /// </summary>
        /// <param name="id">File identifier (MongoDB ObjectId)</param>
        /// <returns>True if file exists, false otherwise</returns>
        Task<bool> FileExistsAsync(string id);

        /// <summary>
        /// Delete a file by its ID
        /// </summary>
        /// <param name="id">File identifier (MongoDB ObjectId)</param>
        /// <returns>True if file was deleted, false if not found</returns>
        Task<bool> DeleteFileAsync(string id);

        /// <summary>
        /// Delete files older than the specified number of minutes
        /// </summary>
        /// <param name="maxAgeMinutes">Maximum age in minutes for files</param>
        /// <returns>Number of files deleted</returns>
        Task<long> CleanupOldFilesAsync(int maxAgeMinutes);
    }
}
