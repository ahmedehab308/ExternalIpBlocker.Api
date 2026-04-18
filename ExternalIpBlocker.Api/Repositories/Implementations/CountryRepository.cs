using ExternalIpBlocker.Api.Repositories.Abstractions;
using System.Collections.Concurrent;

namespace ExternalIpBlocker.Api.Repositories.Implementations
{
    public class CountryRepository : ICountryRepository
    {
        public ConcurrentDictionary<string, string> PermanentBlocks { get; } = new();
        public ConcurrentDictionary<string, DateTime> TemporalBlocks { get; } = new();
    }
}
