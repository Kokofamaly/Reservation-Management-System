using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Models;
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

            return Ok(rooms);
        }

        [HttpGet("{roomId:int}")]
        public async Task<IActionResult> GetRoom(int roomId)
        {
            var room = await roomService.GetRoom(roomId);

            return Ok(room);
        }

        [HttpPost]
        public async Task<IActionResult> CreateRoom(string name, int capacity, string location, bool isActive)
        {
            var room = new Room
            {
                Name = name, 
                Capacity = capacity, 
                Location = location, 
                IsActive = isActive
            };

            await roomService.CreateRoom(room);

            return Ok();
        }

        [HttpPut("{roomId:int}")]
        public async Task<IActionResult> UpdateRoom(int roomId, string name, int capacity, string location, bool isActive)
        {
            var updatedRoom = new Room
            {
                Name = name, 
                Capacity = capacity, 
                Location = location, 
                IsActive = isActive
            };
            
            var room = await roomService.UpdateRoom(roomId, updatedRoom);

            if(room == null) return NotFound();

            return NoContent();
        }
    }
}
