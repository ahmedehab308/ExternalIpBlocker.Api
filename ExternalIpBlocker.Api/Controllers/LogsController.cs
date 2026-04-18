using ExternalIpBlocker.Api.Services.Abstractions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ExternalIpBlocker.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LogsController : ControllerBase
    {
        private readonly ILoggingService _loggingService;
        public LogsController(ILoggingService loggingService) => _loggingService = loggingService;

        [HttpGet("blocked-attempts")] 
        public IActionResult GetLogs([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var logs = _loggingService.GetLogs(page, pageSize);
            return Ok(logs);
        }
    }
}
