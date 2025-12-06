using Microsoft.EntityFrameworkCore;
using OpenShelf.Data;
using OpenShelf.Models;

namespace OpenShelf.Services
{
    /// <summary>
    /// Background service responsible for automatically cancelling
    /// expired reservations (status = Ready) after 72 hours.
    /// Runs every 30 minutes.
    /// </summary>
    public class ReservationCleanupService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public ReservationCleanupService(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        /// <summary>
        /// Main background execution loop.
        /// Runs periodically until the application stops.
        /// </summary>
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                // Wait 30 minutes between checks
                await Task.Delay(TimeSpan.FromMinutes(30), stoppingToken);

                using var scope = _scopeFactory.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                var now = DateTime.Now;

                // Fetch reservations that were marked as "Ready" more than 72 hours ago
                var expired = await context.Reservations
                    .Where(r => r.Status == "Ready" &&
                                EF.Functions.DateDiffHour(r.ReservationDate, now) >= 72)
                    .ToListAsync(stoppingToken);

                if (expired.Any())
                {
                    foreach (var r in expired)
                    {
                        // Mark reservation as cancelled
                        r.Status = "Cancelled";

                        // Add a notification for the user
                        context.Notifications.Add(new Notification
                        {
                            UserId = r.UserId,
                            Title = "Reservation Cancelled",
                            Message = $"Your reservation for book '{r.BookId}' expired after 72h.",
                            Date = DateTime.Now,
                            IsRead = false
                        });
                    }

                    await context.SaveChangesAsync(stoppingToken);
                }
            }
        }
    }
}
