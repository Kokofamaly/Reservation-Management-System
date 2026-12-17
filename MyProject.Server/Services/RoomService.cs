using Microsoft.EntityFrameworkCore;
using Models;
using MyProject.Data;

namespace Services;

public class RoomService(AppDbContext dbContext)
{
    public async Task<IEnumerable<Room>> GetRooms() 
    => await dbContext.Rooms.ToListAsync();

    public async Task<Room?> GetRoom(int roomId) 
    => await dbContext.Rooms.FindAsync(roomId);

    public async Task CreateRoom(Room room)
    {
        await dbContext.Rooms.AddAsync(room);
    }

    public async Task<Room?> UpdateRoom(int roomId, Room updatedRoom)
    {
        var room = await dbContext.Rooms.FindAsync(roomId);

        if(room != null)
        {
            room.Bookings = updatedRoom.Bookings;
            room.Capacity = updatedRoom.Capacity;
            room.Name = updatedRoom.Name;
            room.Location = updatedRoom.Location;
            room.IsActive = updatedRoom.IsActive;

            await dbContext.SaveChangesAsync();
        }

        return room;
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