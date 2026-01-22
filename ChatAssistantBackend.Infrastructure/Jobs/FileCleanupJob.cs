using ChatAssistantBackend.Infrastructure.Configuration.Jobs;
using ChatAssistantBackend.Services;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ChatAssistantBackend.Infrastructure.Jobs
{
    /// <summary>
    /// Background job that periodically deletes old files from the file server
    /// </summary>
    public class FileCleanupJob : BackgroundService
    {
        private readonly ILogger<FileCleanupJob> _logger;
        private readonly IFileServerService _fileServerService;
        private readonly FileCleanupJobConfiguration _configuration;

        public FileCleanupJob(
            ILogger<FileCleanupJob> logger,
            IFileServerService fileServerService,
            IOptions<FileCleanupJobConfiguration> configuration)
        {
            _logger = logger;
            _fileServerService = fileServerService;
            _configuration = configuration.Value;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            if (!_configuration.Enabled)
            {
                _logger.LogDebug("File cleanup job is disabled");
                return;
            }

            _logger.LogDebug("File cleanup job started with interval: {minutes} minutes, max age: {ageMinutes} minutes",
                _configuration.IntervalMinutes, _configuration.FileMaxAgeMinutes);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    _logger.LogDebug("Starting file cleanup execution");

                    var deletedCount = await _fileServerService.CleanupOldFilesAsync(_configuration.FileMaxAgeMinutes);

                    _logger.LogDebug("File cleanup execution completed, deleted {count} files", deletedCount);
                }
                catch (Exception ex)
                {
                    _logger.LogDebug(ex, "Error occurred during file cleanup execution");
                }

                // Wait for the configured interval before next execution
                await Task.Delay(TimeSpan.FromMinutes(_configuration.IntervalMinutes), stoppingToken);
            }

            _logger.LogDebug("File cleanup job stopped");
        }
    }
}
