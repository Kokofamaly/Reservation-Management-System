using Microsoft.EntityFrameworkCore;
using Data.Models;
using Dto;
using Data.Models.Enums;
using Data;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Services;

public class RoomService(ILogger<RoomService> logger, AppDbContext dbContext, RedisCacheService cache)
{
    private const string AllRoomsKey = "rooms:all:v1";

    private static string RoomKey(int id)
        => $"rooms:{id}:v1";

    private static readonly TimeSpan CacheTtl =
        TimeSpan.FromMinutes(5);
    public async Task<IEnumerable<Room>> GetRooms()
    {
        var cached = await cache.GetAsync<List<Room>>(AllRoomsKey);

        if(cached != null) return cached;

        var rooms = await dbContext.Rooms.AsNoTracking().ToListAsync();

        await cache.SetAsync(AllRoomsKey, rooms, CacheTtl);

        return rooms;
    }

    public async Task<Room?> GetRoom(int roomId){

        string key = RoomKey(roomId);
        var cached = await cache.GetAsync<Room>(key);
        
        if ( cached != null) return cached;

        var room = await dbContext.Rooms.FindAsync(roomId);

        if(room != null)
            await cache.SetAsync(key, room, CacheTtl);

        return room;
    }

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

        await cache.RemoveAsync(AllRoomsKey);
        
        return new RoomServiceResponse{ Room = room, Response = RoomServiceResponseEnum.Created};
    }

    public async Task<RoomServiceResponse> UpdateRoom(int roomId, UpdateRoomDto updatedRoomDto)
    {
        var room = await dbContext.Rooms.FindAsync(roomId);

        if(room == null) 
            return new RoomServiceResponse{ Response = RoomServiceResponseEnum.RoomNotFound };

        string key = RoomKey(roomId);

        // If there are gonna be MORE THAN ONE admin, then concurrency control must be implemented.
        room.Capacity = updatedRoomDto.Capacity;
        room.Name = updatedRoomDto.Name;
        room.Location = updatedRoomDto.Location;
        room.IsActive = updatedRoomDto.IsActive;

        await dbContext.SaveChangesAsync();

        logger.LogInformation("Room {id} was updated.", room.Id);

        // Invalidation of cache
        await Task.WhenAll(cache.RemoveAsync(key), cache.RemoveAsync(AllRoomsKey));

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