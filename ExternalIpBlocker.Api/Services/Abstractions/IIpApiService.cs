using ExternalIpBlocker.Api.Models.DTOs;

namespace ExternalIpBlocker.Api.Services.Abstractions
{
    public interface IIpApiService
    {
        Task<IpDetailsResponse?> GetIpDetailsAsync(string ipAddress);
    }
}
