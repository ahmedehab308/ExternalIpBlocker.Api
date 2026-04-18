using ExternalIpBlocker.Api.Models.Entities;
using ExternalIpBlocker.Api.Repositories.Abstractions;
using System.Collections.Concurrent;

namespace ExternalIpBlocker.Api.Repositories.Implementations
{
    public class LogRepository : ILogRepository
    {
        private readonly ConcurrentBag<BlockedAttempt> _logs = new(); 

        public void AddLog(BlockedAttempt attempt) => _logs.Add(attempt);
        public IEnumerable<BlockedAttempt> GetLogs() => _logs.AsEnumerable();
    }
}
