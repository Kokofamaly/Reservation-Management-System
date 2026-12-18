using Models.Enums;

namespace Models.Dto;

public class BookingResponseDto
{
    public Guid Id { get; set; }
    public int RoomId { get; set; }
    public BookingStatus Status { get; set; }
    public DateTimeOffset StartAt { get; set; }
    public DateTimeOffset EndAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset ConfirmationDeadline { get; set; }

}