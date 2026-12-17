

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

        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var notifications = await dbContext.Notifications.Where(n => !n.NotificatedAt.HasValue).OrderBy(n => n.CreatedAt).Take(100).ToListAsync(cancellationToken);
        
        foreach(var notification in notifications)
        {
            // !!! if fails after logging, NotificatedAt still is NULL.
            logger.LogInformation(notification.Message);
            notification.NotificatedAt = DateTimeOffset.UtcNow;
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
