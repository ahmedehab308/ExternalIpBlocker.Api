namespace ExternalIpBlocker.Api.Models.Entities
{
    public class TemporalBlock
    {
        public string CountryCode { get; set; } = string.Empty;
        public DateTime ExpirationTime { get; set; }
    }
}
