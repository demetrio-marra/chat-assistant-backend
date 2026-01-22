using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChatAssistantBackend.API.V1.Controllers
{
    /// <summary>
    /// Health check controller for liveness and readiness probes
    /// </summary>
    [Route("api/v{apiVersion:apiVersion}/[controller]")]
    [ApiController]
    [ApiVersion(1.0)]
    [AllowAnonymous]
    public class HealthController : ControllerBase
    {
        private readonly ILogger<HealthController> _logger;

        /// <summary>
        /// Constructor for HealthController
        /// </summary>
        /// <param name="logger"></param>
        public HealthController(ILogger<HealthController> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Liveness probe endpoint for Kubernetes
        /// </summary>
        /// <returns>HTTP 200 OK if the application is alive</returns>
        [HttpGet("liveness")]
        public ActionResult Liveness()
        {
            _logger.LogDebug("Liveness probe executed");
            return Ok();
        }

        /// <summary>
        /// Readiness probe endpoint for Kubernetes
        /// </summary>
        /// <returns>HTTP 200 OK if the application is ready to accept traffic</returns>
        [HttpGet("readiness")]
        public ActionResult Readiness()
        {
            _logger.LogDebug("Readiness probe executed");
            return Ok();
        }
    }
}
