using ExternalIpBlocker.Api.Models.Entities;

namespace ExternalIpBlocker.Api.Repositories.Abstractions
{
    public interface ILogRepository
    {
        void AddLog(BlockedAttempt attempt);
        IEnumerable<BlockedAttempt> GetLogs();
    }
}
