using System.ComponentModel.DataAnnotations;
using Data.Models.Enums;

namespace Dto;

public class BookingResponseDto
{
    [Required]
    public Guid Id { get; set; }
    [Required]
    public int RoomId { get; set; }
    [Required]
    public BookingStatus Status { get; set; }
    [Required]
    public DateTimeOffset StartAt { get; set; }
    [Required]
    public DateTimeOffset EndAt { get; set; }
    [Required]
    public DateTimeOffset CreatedAt { get; set; }
    [Required]
    public DateTimeOffset ConfirmationDeadline { get; set; }

}