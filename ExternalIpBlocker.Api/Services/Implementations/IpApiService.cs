using ExternalIpBlocker.Api.Infrastructure;
using ExternalIpBlocker.Api.Models.DTOs;
using ExternalIpBlocker.Api.Services.Abstractions;
using Microsoft.Extensions.Options;

namespace ExternalIpBlocker.Api.Services.Implementations
{
    public class IpApiService : IIpApiService
    {
        private readonly HttpClient _httpClient;
        private readonly ExternalApiSettings _settings;
        private readonly ILogger<IpApiService> _logger;

        public IpApiService(HttpClient httpClient, IOptions<ExternalApiSettings> options, ILogger<IpApiService> logger)
        {
            _httpClient = httpClient;
            _settings = options.Value;
            _logger = logger;
        }

        public async Task<IpDetailsResponse?> GetIpDetailsAsync(string ipAddress)
        {
            try
            {
                var fullUrl = $"{_settings.BaseUrl.TrimEnd('/')}/{ipAddress}/json/";

                var request = new HttpRequestMessage(HttpMethod.Get, fullUrl);
                request.Headers.Add("User-Agent", "ExternalIpBlocker-App");

                var response = await _httpClient.SendAsync(request);

                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<IpDetailsResponse>();
                }

                _logger.LogWarning($"External API returned error: {response.StatusCode}");
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling External IP API");
                return null;
            }
        }
    }
    
}
