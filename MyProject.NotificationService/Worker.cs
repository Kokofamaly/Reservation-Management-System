

using Microsoft.EntityFrameworkCore;
using MyProject.Data;

namespace MyProject.NotificationService;

public class Worker(ILogger<Worker> logger, IServiceScopeFactory scopeFactory) : BackgroundService
{
    private const int MaxAttempts = 10;
    private static readonly TimeSpan MaxBackoff = TimeSpan.FromMinutes(5);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessNotifications(stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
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
        var now = DateTimeOffset.UtcNow;

        var notifications = await dbContext.Notifications
            .FromSqlInterpolated($"""
                SELECT * FROM "Notifications"
                WHERE "NotificatedAt" IS NULL
                  AND "Attempts" < {MaxAttempts}
                  AND ("NextAttemptAt" IS NULL OR "NextAttemptAt" <= {now})
                ORDER BY "CreatedAt", "Id"
                LIMIT 100
                FOR UPDATE SKIP LOCKED
                """).ToListAsync(cancellationToken);


        foreach (var notification in notifications)
        {
            if(cancellationToken.IsCancellationRequested) break;

            try
            {
                logger.LogInformation(
                    "Notification {NotificationId}: {Message}",
                    notification.Id,
                    notification.Message);

                notification.NotificatedAt = now;
            }
            catch(OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                break;
            }
            catch(Exception ex)
            {
                notification.Attempts++;
                notification.LastError = ex.Message;
                notification.NextAttemptAt = now + TimeSpan.FromSeconds(Math.Min(5 * Math.Pow(2, notification.Attempts), MaxBackoff.TotalSeconds));

                if(notification.Attempts >= MaxAttempts)
                {
                    logger.LogCritical(ex,
                        "Notification {NotificationId} failed {Attempts} times and will not be retried",
                        notification.Id, notification.Attempts);
                }
                else
                {
                    logger.LogWarning(ex,
                        "Failed to publish notification {NotificationId}, attempt {Attempts}/{MaxAttempts}, next try at {NextAttemptAt}",
                        notification.Id, notification.Attempts, MaxAttempts, notification.NextAttemptAt);
                }
            }

        }

        await dbContext.SaveChangesAsync();
        await transaction.CommitAsync();
    }
}
