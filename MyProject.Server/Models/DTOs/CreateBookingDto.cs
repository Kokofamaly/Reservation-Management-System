using Models.Enums;

namespace Models;

public class CreateBookingDto
{
    public int RoomId { get; set; }
    public DateTimeOffset StartAt { get; set; }
    public DateTimeOffset EndAt { get; set; }
}
