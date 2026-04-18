using ExternalIpBlocker.Api.Models.Entities;

namespace ExternalIpBlocker.Api.Services.Abstractions
{
    public interface ILoggingService
    {
        void LogAttempt(BlockedAttempt attempt);
        IEnumerable<BlockedAttempt> GetLogs(int page, int pageSize);
    }
}
