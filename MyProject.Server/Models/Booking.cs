namespace Models;

public class Booking
{
    public Guid Id { get; set; }
    public int RoomId { get; set; }
    public Room Room { get; set; } = null!;
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public BookingStatus Status { get; set; }
    public DateTimeOffset StartAt { get; set; }
    public DateTimeOffset EndAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset ConfirmationDeadline { get; set; }

}

public enum BookingStatus
{
    Pending, Confirmed, Canceled, Expired
}