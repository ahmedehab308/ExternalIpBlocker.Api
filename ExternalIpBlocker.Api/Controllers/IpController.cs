using ExternalIpBlocker.Api.Models.Entities;
using ExternalIpBlocker.Api.Services.Abstractions;
using ExternalIpBlocker.Api.Services.Implementations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace ExternalIpBlocker.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IpController : ControllerBase
    {
        private readonly IIpApiService _ipApiService;
        private readonly ICountryService _countryService;
        private readonly ILoggingService _loggingService;

        public IpController(
            IIpApiService ipApiService,
            ICountryService countryService,
            ILoggingService loggingService)
        {
            _ipApiService = ipApiService;
            _countryService = countryService;
            _loggingService = loggingService;
        }

        [HttpGet("lookup")]
        public async Task<IActionResult> Lookup([FromQuery] string? ipAddress)
        {
            if (string.IsNullOrEmpty(ipAddress))
            {
                ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();

                if (ipAddress == "::1" || string.IsNullOrEmpty(ipAddress))
                {
                    ipAddress = "163.121.12.12"; 
                }
            }

            if (!IPAddress.TryParse(ipAddress, out _))
            {
                return BadRequest("Invalid IP Address format.");
            }

            var result = await _ipApiService.GetIpDetailsAsync(ipAddress);

            if (result == null)
            {
                return StatusCode(500, "Unable to fetch IP details from external service.");
            }

            return Ok(result);
        }


        [HttpGet("check-block")]
        public async Task<IActionResult> CheckBlock()
        {
            var callerIp = HttpContext.Connection.RemoteIpAddress?.ToString();

            if (string.IsNullOrEmpty(callerIp) || callerIp == "::1")
                callerIp = "163.121.12.12"; 

            var details = await _ipApiService.GetIpDetailsAsync(callerIp);

            if (details == null || string.IsNullOrEmpty(details.CountryCode))
            {
                return StatusCode(502, "External Provider error or invalid IP.");
            }

            var isBlocked = _countryService.IsCountryBlocked(details.CountryCode);

            _loggingService.LogAttempt(new BlockedAttempt
            {
                IpAddress = callerIp,
                CountryCode = details.CountryCode, 
                Timestamp = DateTime.UtcNow,
                BlockedStatus = isBlocked, 
                UserAgent = Request.Headers["User-Agent"].ToString()
            });

            return Ok(new
            {
                IsBlocked = isBlocked,
                Country = details.CountryCode,
                Ip = callerIp
            });
        }
    }
}
