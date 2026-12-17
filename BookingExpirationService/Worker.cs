using Microsoft.EntityFrameworkCore;
using Models;
using MyProject.Data;

namespace BookingExpirationService;

public class Worker(ILogger<Worker> logger, IServiceScopeFactory scopeFactory) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessBooking(stoppingToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error processing notifications");
            }
            if (logger.IsEnabled(LogLevel.Information))
            {
                logger.LogInformation("Worker running at: {time}", DateTimeOffset.UtcNow);
            }
            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
        }
    }

    private async Task ProcessBooking(CancellationToken cancellationToken)
    {
        using var scope = scopeFactory.CreateScope();
        
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var now = DateTimeOffset.UtcNow;
        var bookings = await dbContext.Bookings.Where(b => now > b.ConfirmationDeadline && b.Status == BookingStatus.Pending).OrderBy(b => b.CreatedAt).Take(100).ToListAsync(cancellationToken);
        
        foreach(var booking in bookings)
        {
            await dbContext.Bookings.ExecuteUpdateAsync(setter => setter.SetProperty(b => b.Status, BookingStatus.Expired), cancellationToken);
            await dbContext.Notifications.AddAsync(new Notification
            {
                EventType = "Booking-Expired",
                Message = $"Booking {booking.Id} for room #{booking.RoomId} on {booking.StartAt}-{booking.EndAt} expired.",
                CreatedAt = DateTimeOffset.UtcNow
            });
        }
    }
}
