using ExternalIpBlocker.Api.Models.Entities;
using ExternalIpBlocker.Api.Repositories.Abstractions;
using ExternalIpBlocker.Api.Services.Abstractions;
using System.Collections.Concurrent;

namespace ExternalIpBlocker.Api.Services.Implementations
{
    public class LoggingService : ILoggingService
    {
        private readonly ILogRepository _logRepository;

        public LoggingService(ILogRepository logRepository)
        {
            _logRepository = logRepository;
        }

        public void LogAttempt(BlockedAttempt attempt)
        {
            _logRepository.AddLog(attempt);
        }

        public IEnumerable<BlockedAttempt> GetLogs(int page, int pageSize)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;

            return _logRepository.GetLogs()
                        .OrderByDescending(l => l.Timestamp)
                        .Skip((page - 1) * pageSize)
                        .Take(pageSize);
        }
    }
}
