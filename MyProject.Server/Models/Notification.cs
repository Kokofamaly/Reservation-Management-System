namespace Models;

public class Notification
{
    public Guid Id { get; set; }
    public string EventType { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? NotificatedAt { get; set; }
    public DateTimeOffset? ProcessingAt { get; set; }
    public int RetryCount { get; set; }
}