using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Models;
using Models.Enums;
using Models.Dto;
using Services;

namespace MyProject.Server.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingsController(BookingService bookingService, RoomService roomService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetBookings()
        {
            if(!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId)) return Unauthorized();
            
            var bookings = (await bookingService.GetUserBookings(userId)).Select(b => new BookingResponseDto
            {
                Id = b.Id,
                RoomId = b.RoomId,
                Status = b.Status,
                StartAt = b.StartAt,
                EndAt = b.EndAt,
                CreatedAt = b.CreatedAt,
                ConfirmationDeadline = b.ConfirmationDeadline
            });

            return Ok(bookings);
        }

        [HttpGet("{bookingId:guid}")]
        public async Task<IActionResult> GetBooking(Guid bookingId)
        {
            if(!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId)) return Unauthorized();
            var booking = await bookingService.GetBooking(bookingId, userId);

            if(booking == null) return NotFound();

            var bookingDto = new BookingResponseDto
            {
                Id = booking.Id,
                RoomId = booking.RoomId,
                Status = booking.Status,
                StartAt = booking.StartAt,
                EndAt = booking.EndAt,
                CreatedAt = booking.CreatedAt,
                ConfirmationDeadline = booking.ConfirmationDeadline
            };

            return Ok(bookingDto);
        }

        [HttpPost("{roomId:int}")]
        public async Task<IActionResult> BookRoom(int roomId, DateTimeOffset startAt, DateTimeOffset endAt)
        {
            if(!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId)) return Unauthorized();

            var now = DateTimeOffset.UtcNow;

            var booking = new Booking
            {
                RoomId = roomId,
                UserId = userId,
                Status = BookingStatus.Pending,
                StartAt = startAt,
                EndAt = endAt,
                CreatedAt = now,
                ConfirmationDeadline = now.AddMinutes(5)
            };

            var result = await bookingService.CreateBooking(booking);

            switch (result.Response)
            {
                case BookingServiceResponseEnum.Created:
                    var dto = new BookingResponseDto
                    {
                        Id = result.Booking!.Id,
                        RoomId = result.Booking.RoomId,
                        Status = result.Booking.Status,
                        StartAt = result.Booking.StartAt,
                        EndAt = result.Booking.EndAt,
                        CreatedAt = result.Booking.CreatedAt,
                        ConfirmationDeadline = result.Booking.ConfirmationDeadline
                    };
                    return Ok(dto);

                case BookingServiceResponseEnum.InvalidTimeframe:
                    return BadRequest("Invalid timeframe");

                case BookingServiceResponseEnum.RoomNotFound:
                    return NotFound("Room Not Found.");

                case BookingServiceResponseEnum.RoomIsInactive:
                    return Conflict("Room is inactive");

                case BookingServiceResponseEnum.RoomUnavailable:
                    return Conflict("Room is unavailable.");

                default: return StatusCode(500);
            }
        }

        [HttpPatch("{bookingId:guid}/confirm")]
        public async Task<IActionResult> ConfirmBooking(Guid bookingId)
        {
            var result = await bookingService.ConfirmBooking(bookingId);

            switch (result.Response)
            {
                case BookingServiceResponseEnum.Updated:
                    return NoContent();
                
                case BookingServiceResponseEnum.FailedToUpdate:
                    return BadRequest("Failed to Confirm");

                default: return StatusCode(500);
            }
        }

        [HttpPatch("{bookingId:guid}/cancel")]
        public async Task<IActionResult> CancelBooking(Guid bookingId)
        {
            var result = await bookingService.CancelBooking(bookingId);

            switch (result.Response)
            {
                case BookingServiceResponseEnum.Updated:
                    return NoContent();
                
                case BookingServiceResponseEnum.FailedToUpdate:
                    return BadRequest("Failed to Cancel.");

                default: return StatusCode(500);
            }
        }
    }
}
