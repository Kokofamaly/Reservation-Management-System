using System.ComponentModel.DataAnnotations;
using Data.Models.Enums;

namespace Dto;

public class CreateBookingDto
{
    [Required]
    public int RoomId { get; set; }
    [Required]
    [DataType(DataType.DateTime)]
    public DateTimeOffset StartAt { get; set; }
    [Required]
    [DataType(DataType.DateTime)]
    public DateTimeOffset EndAt { get; set; }
}
