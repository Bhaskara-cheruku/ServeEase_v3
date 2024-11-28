using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using ServeEase_v3.Data;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ServeEase_v3.Services
{
    public class DeletePastAvailabilityDatesService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;

        public DeletePastAvailabilityDatesService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                        var pastDates = await dbContext.Availabilities.Where(a => a.AvailableDate < DateTime.Now.Date).ToListAsync();
                        if (pastDates.Any())
                        {
                            dbContext.Availabilities.RemoveRange(pastDates);
                            await dbContext.SaveChangesAsync();
                        }
                    }

                    // Wait for 24 hours before running the task again
                    await Task.Delay(TimeSpan.FromDays(1), stoppingToken);
                }
                catch (Exception ex)
                {
                    // Log the exception (use a logger if configured)
                    Console.WriteLine($"Error in AvailabilityCleanupService: {ex.Message}");
                }
            }
        }
    }
}
