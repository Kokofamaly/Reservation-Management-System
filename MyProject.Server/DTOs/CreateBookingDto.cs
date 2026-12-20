using Data.Models.Enums;

namespace Dto;

public class CreateBookingDto
{
    public int RoomId { get; set; }
    public DateTimeOffset StartAt { get; set; }
    public DateTimeOffset EndAt { get; set; }
}
