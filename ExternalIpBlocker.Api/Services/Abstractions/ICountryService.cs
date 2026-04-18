namespace ExternalIpBlocker.Api.Services.Abstractions
{
    public interface ICountryService
    {
        bool BlockCountry(string countryCode);
        bool UnblockCountry(string countryCode);
        IEnumerable<string> GetBlockedCountries(int page, int pageSize, string? search);
        bool AddTemporalBlock(string countryCode, int durationMinutes);
        void CleanupExpiredBlocks();
        bool IsValidCountryCode(string countryCode);
        bool IsCountryBlocked(string countryCode);


    }
}
