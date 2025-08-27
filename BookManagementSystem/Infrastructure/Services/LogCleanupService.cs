
using System.Runtime.InteropServices;
using BookManagementSystem.Data;

namespace BookManagementSystem.Infrastructure.Services
{
    public class LogCleanupService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<LogCleanupService> _logger;   // Inject the logger

        public LogCleanupService(IServiceProvider serviceProvider, ILogger<LogCleanupService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while(!stoppingToken.IsCancellationRequested)
            {
                await CleanupOldLoginLogsAsync();
                await Task.Delay(TimeSpan.FromHours(24), stoppingToken);
            }
        }

        private async Task CleanupOldLoginLogsAsync()
        {
            using var scope=_serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<BookManagementContext>();

            string timeZoneId = RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? "India Standard Time" : "Asia/Kolkata";

            //get the indian time standard time zone
           TimeZoneInfo indiaTimeZone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);

            //calculate the cutoff time: 1 day ago in IST
            var cutoff= TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow.AddDays(-1), indiaTimeZone);

            //Query old login logs
            var oldLogs = dbContext.ActivityLogs
                .Where(log => log.Timestamp < cutoff);


            // Remove old login logs
            dbContext.ActivityLogs.RemoveRange(oldLogs);
            await dbContext.SaveChangesAsync(); 

            // log the cleanup activity(optional for debugging and tracking)
            _logger.LogInformation("Deleted old login logs older than 1 day as of {time}", DateTime.UtcNow);
        }
    }
}
