using ChatAssistantBackend.Models;

namespace ChatAssistantBackend.Application.Repositories
{
    /// <summary>
    /// Repository interface for file storage operations
    /// </summary>
    public interface IFileRepository
    {
        /// <summary>
        /// Save file metadata and content
        /// </summary>
        /// <param name="metadata">File metadata</param>
        /// <param name="fileContent">File content as stream</param>
        /// <returns>Saved file metadata with generated ID</returns>
        Task<FileMetadata> SaveFileAsync(FileMetadata metadata, Stream fileContent);

        /// <summary>
        /// Get file content by ID
        /// </summary>
        /// <param name="id">File identifier (MongoDB ObjectId)</param>
        /// <returns>File stream, or null if not found</returns>
        Task<Stream?> GetFileContentAsync(string id);

        /// <summary>
        /// Get file metadata by ID
        /// </summary>
        /// <param name="id">File identifier (MongoDB ObjectId)</param>
        /// <returns>File metadata, or null if not found</returns>
        Task<FileMetadata?> GetFileMetadataAsync(string id);

        /// <summary>
        /// Check if file exists
        /// </summary>
        /// <param name="id">File identifier (MongoDB ObjectId)</param>
        /// <returns>True if file exists, false otherwise</returns>
        Task<bool> FileExistsAsync(string id);

        /// <summary>
        /// Delete file and its metadata
        /// </summary>
        /// <param name="id">File identifier (MongoDB ObjectId)</param>
        /// <returns>True if file was deleted, false if not found</returns>
        Task<bool> DeleteFileAsync(string id);

        /// <summary>
        /// Delete files older than the specified date
        /// </summary>
        /// <param name="olderThan">Delete files uploaded before this date</param>
        /// <returns>Number of files deleted</returns>
        Task<long> DeleteFilesOlderThanAsync(DateTime olderThan);
    }
}
