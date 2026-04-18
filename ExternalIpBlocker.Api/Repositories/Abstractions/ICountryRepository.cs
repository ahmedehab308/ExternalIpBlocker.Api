using System.Collections.Concurrent;

namespace ExternalIpBlocker.Api.Repositories.Abstractions
{
    public interface ICountryRepository
    {
        ConcurrentDictionary<string, string> PermanentBlocks { get; }
        ConcurrentDictionary<string, DateTime> TemporalBlocks { get; }
    }
}
