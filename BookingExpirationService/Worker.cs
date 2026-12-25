using Microsoft.EntityFrameworkCore;
using Data.Models;
using Data.Models.Enums;
using Data;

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
        await using var scope = scopeFactory.CreateAsyncScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        var now = DateTimeOffset.UtcNow;

        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        var bookings = await dbContext.Bookings
            .AsNoTracking()
            .Where(b =>
                b.Status == BookingStatus.Pending &&
                b.ConfirmationDeadline <= now)
            .OrderBy(b => b.CreatedAt)
            .Take(100)
            .Select(b => new
            {
                b.Id,
                b.UserId,
                b.RoomId,
                b.StartAt,
                b.EndAt
            })
            .ToListAsync(cancellationToken);

        foreach (var booking in bookings)
        {
            var updated = await dbContext.Bookings
                .Where(b =>
                    b.Id == booking.Id &&
                    b.Status == BookingStatus.Pending &&
                    now > b.ConfirmationDeadline)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(
                        b => b.Status,
                        BookingStatus.Expired),
                    cancellationToken);

            if (updated == 0)
                continue;

            dbContext.Notifications.Add(new Notification
            {
                EventType = "Booking-Expired",
                Message = $"Booking {booking.Id} for room #{booking.RoomId} on {booking.StartAt}-{booking.EndAt} expired.",
                CreatedAt = now
            });
            logger.LogInformation("Booking-{bookingId}'s status set to expired.", booking.Id);
            
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        logger.LogInformation("{bookings} expired", bookings.Count);
    }
}
