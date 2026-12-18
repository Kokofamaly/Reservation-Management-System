

using Microsoft.EntityFrameworkCore;
using MyProject.Data;

namespace MyProject.NotificationService;

public class Worker(ILogger<Worker> logger, IServiceScopeFactory scopeFactory) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessNotifications(stoppingToken);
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

    private async Task ProcessNotifications(CancellationToken cancellationToken)
    {
        using var scope = scopeFactory.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        var notifications = await dbContext.Notifications
            .FromSqlInterpolated($"SELECT * FROM \"Notifications\" WHERE \"NotificatedAt\" IS NULL ORDER BY \"CreatedAt\", \"Id\" LIMIT 100 FOR UPDATE SKIP LOCKED")
            .ToListAsync(cancellationToken);

        var now = DateTimeOffset.UtcNow;

        foreach (var notification in notifications)
        {
            logger.LogInformation(
                "Notification {NotificationId}: {Message}",
                notification.Id,
                notification.Message);

            notification.NotificatedAt = now;
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }
}
