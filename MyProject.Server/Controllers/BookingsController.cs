using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Models;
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
            
            var bookings = await bookingService.GetUserBookings(userId);

            return Ok(bookings);
        }

        [HttpGet("{bookingId:guid}")]
        public async Task<IActionResult> GetBooking(Guid bookingId)
        {
            if(!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId)) return Unauthorized();
            var booking = await bookingService.GetBooking(bookingId, userId);

            return Ok(booking);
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

            await bookingService.CreateBooking(booking);

            return Ok();
        }

        [HttpPatch("{bookingId:guid}/confirm")]
        public async Task<IActionResult> ConfirmBooking(Guid bookingId)
        {
            await bookingService.ConfirmBooking(bookingId);
            
            return NoContent();
        }

        [HttpPatch("{bookingId:guid}/cancel")]
        public async Task<IActionResult> CancelBooking(Guid bookingId)
        {
            await bookingService.CancelBooking(bookingId);

            return NoContent();
        }
    }
}
