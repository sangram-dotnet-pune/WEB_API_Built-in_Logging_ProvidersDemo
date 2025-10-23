using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WEB_API_Built_in_Logging_ProvidersDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BuiltInLoggingController : ControllerBase
    {

        private readonly ILogger<BuiltInLoggingController> _logger;

        public BuiltInLoggingController(ILogger<BuiltInLoggingController> logger)
        {
            _logger = logger;
        }

        [HttpGet("test")]
        public IActionResult TestLogging()
        {
            _logger.LogTrace("This is a TRACE log — low level info.");
            _logger.LogDebug("This is a DEBUG log — developer-focused info.");
            _logger.LogInformation("This is an INFORMATION log — general info.");
            _logger.LogWarning("This is a WARNING log — something unexpected.");
            _logger.LogError("This is an ERROR log — something failed.");
            _logger.LogCritical("This is a CRITICAL log — serious failure!");

            return Ok("Logs have been written using EventSource, EventLog, and TraceSource!");
        }
    }
}
