using ExternalIpBlocker.Api.Services.Abstractions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ExternalIpBlocker.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CountriesController : ControllerBase
    {
        private readonly ICountryService _countryService;

        public CountriesController(ICountryService countryService)
        {
            _countryService = countryService;
        }

        [HttpPost("block")]
        public IActionResult BlockCountry([FromBody] string countryCode)
        {
            if (string.IsNullOrWhiteSpace(countryCode))
            {
                return BadRequest("Country code is required.");
            }

            var success = _countryService.BlockCountry(countryCode);

            if (!success)
            {
                return Conflict(new { Message = $"Country '{countryCode}' is already blocked." });
            }

            return Ok(new { Message = $"Country '{countryCode}' blocked successfully." });
        }

        [HttpDelete("block/{countryCode}")]
        public IActionResult UnblockCountry(string countryCode)
        {
            var result = _countryService.UnblockCountry(countryCode);

            if (!result)
                return NotFound("Country not found in blocked list.");

            return Ok(new { Message = $"Country {countryCode.ToUpper()} unblocked successfully." });
        }

        [HttpGet("blocked")]
        public IActionResult GetBlockedCountries(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;

            var result = _countryService.GetBlockedCountries(page, pageSize, search);
            return Ok(result);
        }

        [HttpPost("temporal-block")]
        public IActionResult TemporalBlock([FromBody] TemporalBlockRequest request)
        {
            if (!_countryService.IsValidCountryCode(request.CountryCode))
            {
                return BadRequest(new { Message = $"'{request.CountryCode}' is not a valid 2-letter ISO country code." });
            }

            if (request.DurationMinutes < 1 || request.DurationMinutes > 1440)
            {
                return BadRequest(new { Message = "Duration must be between 1 and 1440 minutes." });
            }

            var result = _countryService.AddTemporalBlock(request.CountryCode, request.DurationMinutes);

            if (!result)
            {
                return Conflict(new { Message = "Country is already blocked." });
            }

            return Ok(new { Message = $"Country {request.CountryCode.ToUpper()} blocked successfully." });
        }
    }

    public record TemporalBlockRequest(string CountryCode, int DurationMinutes);
}

