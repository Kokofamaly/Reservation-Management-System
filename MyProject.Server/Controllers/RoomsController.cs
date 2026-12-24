using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Data.Models;
using Dto;
using Data.Models.Enums;
using Services;

namespace MyProject.Server.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoomsController(RoomService roomService, BookingService bookingService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetRooms()
        {
            var rooms = await roomService.GetRooms();

            var roomsDto = rooms.Select(room => new RoomResponseDto
            {
                Id = room.Id,
                Name = room.Name,
                Location = room.Location,
                Capacity = room.Capacity,
                IsActive = room.IsActive
            });

            return Ok(roomsDto);
        }

        [HttpGet("{roomId:int}")]
        public async Task<IActionResult> GetRoom(int roomId)
        {
            var room = await roomService.GetRoom(roomId);
            
            if(room == null) return NotFound();

            var bookingsForRoom = 
                (await bookingService.GetBookingsForRoom(roomId))
                .Where(b => 
                    (b.Status == BookingStatus.Pending 
                    || b.Status == BookingStatus.Confirmed) 
                    && b.EndAt > DateTimeOffset.UtcNow)
                .Select(b => new BookingResponseDto
            {
                Id = b.Id,
                RoomId = b.RoomId,
                Status = b.Status,
                StartAt = b.StartAt,
                EndAt = b.EndAt,
                CreatedAt = b.CreatedAt,
                ConfirmationDeadline = b.ConfirmationDeadline
            });

            var roomDto = new RoomResponseDto
            {
                Id = room.Id,
                Name = room.Name,
                Location = room.Location,
                Capacity = room.Capacity,
                IsActive = room.IsActive
            };
            return Ok(new { roomDto, bookingsForRoom });
        }

        [Authorize(Policy = "AdminOnly")]
        [HttpPost]
        public async Task<IActionResult> CreateRoom(CreateRoomDto createRoomDto)
        {
            if(createRoomDto.Capacity <= 0) return BadRequest();
            var result = await roomService.CreateRoom(createRoomDto);

            return result.Response == RoomServiceResponseEnum.Created 
            ? Ok(new RoomResponseDto
            {
                Id = result.Room.Id,
                Name = result.Room.Name,
                Location = result.Room.Location,
                Capacity = result.Room.Capacity,
                IsActive = result.Room.IsActive
            }) : BadRequest();
        }

        [Authorize(Policy = "AdminOnly")]
        [HttpPut("{roomId:int}")]
        public async Task<IActionResult> UpdateRoom(int roomId, UpdateRoomDto updateRoomDto)
        {    
            if(roomId != updateRoomDto.Id) return BadRequest();
            if(updateRoomDto.Capacity <= 0) return BadRequest();

            var result = await roomService.UpdateRoom(roomId, updateRoomDto);

            if(result.Response == RoomServiceResponseEnum.RoomNotFound) return NotFound();

            switch (result.Response)
            {
                case RoomServiceResponseEnum.Updated:
                    return NoContent();
                
                case RoomServiceResponseEnum.RoomNotFound:
                     return NotFound();

                default: return StatusCode(500);
            }
        }
    }
}
