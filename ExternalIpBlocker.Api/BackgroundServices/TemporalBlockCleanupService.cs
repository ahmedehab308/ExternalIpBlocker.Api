using ExternalIpBlocker.Api.Services.Abstractions;

namespace ExternalIpBlocker.Api.BackgroundServices
{
    public class TemporalBlockCleanupService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;

        public TemporalBlockCleanupService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using (var scope = _serviceProvider.CreateScope())
                {
                    var countryService = scope.ServiceProvider.GetRequiredService<ICountryService>();
                    countryService.CleanupExpiredBlocks(); 
                }

                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken); 
            }
        }
    }
    
}
