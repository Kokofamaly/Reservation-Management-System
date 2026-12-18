using Microsoft.EntityFrameworkCore;
using Models;
using Models.Enums;
using MyProject.Data;

namespace Services;

public class RoomService(AppDbContext dbContext)
{
    public async Task<IEnumerable<Room>> GetRooms() 
    => await dbContext.Rooms.ToListAsync();

    public async Task<Room?> GetRoom(int roomId) 
    => await dbContext.Rooms.FindAsync(roomId);

    public async Task<RoomServiceResponse> CreateRoom(Room room)
    {
        await dbContext.Rooms.AddAsync(room);
        await dbContext.SaveChangesAsync();
        
        return new RoomServiceResponse{ Room = room, Response = RoomServiceResponseEnum.Created};
    }

    public async Task<RoomServiceResponse> UpdateRoom(int roomId, Room updatedRoom)
    {
        var room = await dbContext.Rooms.FindAsync(roomId);

        if(room == null) 
            return new RoomServiceResponse{ Response = RoomServiceResponseEnum.RoomNotFound };

        // If there are gonna be MORE THAN ONE admin, then concurrency control must be implemented.
        room.Bookings = updatedRoom.Bookings;
        room.Capacity = updatedRoom.Capacity;
        room.Name = updatedRoom.Name;
        room.Location = updatedRoom.Location;
        room.IsActive = updatedRoom.IsActive;

        await dbContext.SaveChangesAsync();
        return new RoomServiceResponse { Room = room, Response = RoomServiceResponseEnum.Updated };
    }

    public async Task<bool> IsAvailable(int roomId, DateTimeOffset startAt, DateTimeOffset endAt)
    {
        var now = DateTimeOffset.UtcNow;
        return !await dbContext.Bookings.AnyAsync(b => 
            b.RoomId == roomId 
            && ((now > b.ConfirmationDeadline) 
                || (endAt > b.StartAt
                && b.EndAt > startAt 
                && (b.Status == BookingStatus.Pending || b.Status == BookingStatus.Confirmed))));
    }
}