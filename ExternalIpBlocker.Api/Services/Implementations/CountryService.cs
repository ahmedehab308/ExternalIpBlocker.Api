using ExternalIpBlocker.Api.Repositories.Abstractions;
using ExternalIpBlocker.Api.Services.Abstractions;
using System.Collections.Concurrent;
using System.Globalization;

namespace ExternalIpBlocker.Api.Services.Implementations
{
    public class CountryService : ICountryService
    {
        private readonly ICountryRepository _countryRepository;

        public CountryService(ICountryRepository countryRepository)
        {
            _countryRepository = countryRepository;
        }

        public bool BlockCountry(string countryCode)
        {
            var code = countryCode.ToUpper();
            if (_countryRepository.PermanentBlocks.ContainsKey(code))
            {
                return false; 
            }
            try
            {
                var region = new RegionInfo(code);
                return _countryRepository.PermanentBlocks.TryAdd(code, region.EnglishName);
            }
            catch
            {
                return _countryRepository.PermanentBlocks.TryAdd(code, code);
            }
        }

        public bool UnblockCountry(string countryCode)
        {
            var code = countryCode.ToUpper();
            bool removedPermanent = _countryRepository.PermanentBlocks.TryRemove(code, out _);
            bool removedTemporal = _countryRepository.TemporalBlocks.TryRemove(code, out _);
            return removedPermanent || removedTemporal;
        }

        public IEnumerable<string> GetBlockedCountries(int page, int pageSize, string? search)
        {
            var allBlockedCodes = _countryRepository.PermanentBlocks.Keys
                .Concat(_countryRepository.TemporalBlocks.Keys)
                .Distinct();

            if (!string.IsNullOrEmpty(search))
            {
                var s = search.ToUpper();
                allBlockedCodes = allBlockedCodes.Where(code =>
                    code.Contains(s) ||
                    (_countryRepository.PermanentBlocks.TryGetValue(code, out var name) && name.ToUpper().Contains(s))
                );
            }

            return allBlockedCodes.Skip((page - 1) * pageSize).Take(pageSize);
        }

        public bool AddTemporalBlock(string countryCode, int durationMinutes)
        {
            var code = countryCode.ToUpper();
            if (_countryRepository.TemporalBlocks.ContainsKey(code)) return false;

            var expiration = DateTime.UtcNow.AddMinutes(durationMinutes);
            return _countryRepository.TemporalBlocks.TryAdd(code, expiration); 
        }

        public void CleanupExpiredBlocks()
        {
            var now = DateTime.UtcNow;
            foreach (var block in _countryRepository.TemporalBlocks)
            {
                if (block.Value <= now)
                {
                    _countryRepository.TemporalBlocks.TryRemove(block.Key, out _);
                }
            }
        }
        public bool IsCountryBlocked(string countryCode)
        {
            var code = countryCode.ToUpper();
            return _countryRepository.PermanentBlocks.ContainsKey(code) ||
                   _countryRepository.TemporalBlocks.ContainsKey(code);
        }
        public bool IsValidCountryCode(string countryCode)
        {
            if (string.IsNullOrWhiteSpace(countryCode) || countryCode.Length != 2)
                return false;

            try
            {
                var validCountryCodes = CultureInfo.GetCultures(CultureTypes.SpecificCultures)
                    .Select(c => {
                        try { return new RegionInfo(c.Name).TwoLetterISORegionName; }
                        catch { return null; }
                    })
                    .Where(name => name != null)
                    .ToHashSet(); 

                var codeUpper = countryCode.ToUpper();

                if (codeUpper == "XX") return false;

                return validCountryCodes.Contains(codeUpper);
            }
            catch
            {
                return countryCode.Length == 2 && countryCode.All(char.IsLetter);
            }
        }
    }
}
