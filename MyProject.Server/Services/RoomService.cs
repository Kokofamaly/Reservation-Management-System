using Microsoft.EntityFrameworkCore;
using Data.Models;
using Dto;
using Data.Models.Enums;
using Data;

namespace Services;

public class RoomService(ILogger<RoomService> logger,AppDbContext dbContext)
{
    public async Task<IEnumerable<Room>> GetRooms() 
    => await dbContext.Rooms.ToListAsync();

    public async Task<Room?> GetRoom(int roomId) 
    => await dbContext.Rooms.FindAsync(roomId);

    public async Task<RoomServiceResponse> CreateRoom(CreateRoomDto createRoomDto)
    {
        var room = new Room
        {
            Name = createRoomDto.Name, 
            Capacity = createRoomDto.Capacity, 
            Location = createRoomDto.Location, 
            IsActive = createRoomDto.IsActive
        };

        await dbContext.Rooms.AddAsync(room);
        await dbContext.SaveChangesAsync();

        logger.LogInformation("Room {id} was created.", room.Id);
        
        return new RoomServiceResponse{ Room = room, Response = RoomServiceResponseEnum.Created};
    }

    public async Task<RoomServiceResponse> UpdateRoom(int roomId, UpdateRoomDto updatedRoomDto)
    {
        var room = await dbContext.Rooms.FindAsync(roomId);

        if(room == null) 
            return new RoomServiceResponse{ Response = RoomServiceResponseEnum.RoomNotFound };

        // If there are gonna be MORE THAN ONE admin, then concurrency control must be implemented.
        room.Capacity = updatedRoomDto.Capacity;
        room.Name = updatedRoomDto.Name;
        room.Location = updatedRoomDto.Location;
        room.IsActive = updatedRoomDto.IsActive;

        await dbContext.SaveChangesAsync();

        logger.LogInformation("Room {id} was updated.", room.Id);
        return new RoomServiceResponse { Room = room, Response = RoomServiceResponseEnum.Updated };
    }

    public async Task<bool> IsAvailable(int roomId, DateTimeOffset startAt, DateTimeOffset endAt)
    {
        var now = DateTimeOffset.UtcNow;

        return !await dbContext.Bookings.AnyAsync(b => 
            b.RoomId == roomId 
            &&  (b.Status == BookingStatus.Confirmed
                || (
                    b.Status == BookingStatus.Pending
                    && b.ConfirmationDeadline > now
                )) 
            && endAt > b.StartAt
            && b.EndAt > startAt);

    }
}