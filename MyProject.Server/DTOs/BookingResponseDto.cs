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
    [DataType(DataType.DateTime)]
    public DateTimeOffset StartAt { get; set; }
    [Required]
    [DataType(DataType.DateTime)]
    public DateTimeOffset EndAt { get; set; }
    [Required]
    [DataType(DataType.DateTime)]
    public DateTimeOffset CreatedAt { get; set; }
    [Required]
    [DataType(DataType.DateTime)]
    public DateTimeOffset ConfirmationDeadline { get; set; }

}