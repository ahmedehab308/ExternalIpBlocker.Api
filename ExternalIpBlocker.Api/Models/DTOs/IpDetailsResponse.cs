using System.Text.Json.Serialization;

namespace ExternalIpBlocker.Api.Models.DTOs
{
    public class IpDetailsResponse
    {
        [JsonPropertyName("ip")]
        public string Ip { get; set; }

        [JsonPropertyName("country_code")]
        public string CountryCode { get; set; }

        [JsonPropertyName("country_name")]
        public string CountryName { get; set; }

        [JsonPropertyName("org")] 
        public string Isp { get; set; }
    }
}
