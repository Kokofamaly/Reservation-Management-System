using System.ComponentModel.DataAnnotations;
using Data.Models.Enums;

namespace Dto;

public class CreateBookingDto
{
    [Required]
    public int RoomId { get; set; }
    [Required]
    public DateTimeOffset StartAt { get; set; }
    [Required]
    public DateTimeOffset EndAt { get; set; }
}
