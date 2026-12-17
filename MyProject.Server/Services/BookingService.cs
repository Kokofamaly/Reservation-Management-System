using Microsoft.EntityFrameworkCore;
using Models;
using MyProject.Data;

namespace Services;

public class BookingService(AppDbContext dbContext, RoomService roomService)
{
    public async Task CreateBooking(Booking booking)
    {
        if(booking.StartAt >= booking.EndAt) return;

        var now = DateTimeOffset.UtcNow;

        if(now >= booking.StartAt) return;

        // concurrency control
        await using var transaction = await dbContext.Database.BeginTransactionAsync();

        var room = await dbContext.Rooms.FirstOrDefaultAsync(r => r.Id == booking.RoomId);

        if(room == null) return;
        if(!room.IsActive) return;

        // concurrency control
        await dbContext.Database.ExecuteSqlInterpolatedAsync(
            $"SELECT \"Id\" FROM \"Rooms\" WHERE \"Id\" = {room.Id} FOR UPDATE");

        var isAvailable = await roomService.IsAvailable(room.Id, booking.StartAt, booking.EndAt);

        if(!isAvailable) return;
        
        var notification = new Notification
        {
            EventType = "Booking-Created",
            Message = $"User {booking.UserId} created booking {booking.Id} for {booking.RoomId} on {booking.StartAt}-{booking.EndAt}.",
            CreatedAt = now
        };

        await dbContext.Bookings.AddAsync(booking);
        await dbContext.Notifications.AddAsync(notification);
        await dbContext.SaveChangesAsync();

        await transaction.CommitAsync();
    }

    public async Task ConfirmBooking(Guid bookingId)
    {
        await dbContext.Bookings.Where(b => b.Id == bookingId && b.Status == BookingStatus.Pending).ExecuteUpdateAsync(setter => setter.SetProperty(b => b.Status, BookingStatus.Confirmed));
    }

    public async Task CancelBooking(Guid bookingId)
    {
        await dbContext.Bookings.Where(b => b.Id == bookingId && (b.Status == BookingStatus.Pending || b.Status == BookingStatus.Confirmed)).ExecuteUpdateAsync(setter => setter.SetProperty(b => b.Status, BookingStatus.Canceled));
    }

    public async Task<Booking?> GetBooking(Guid bookingId, Guid userId) 
    => await dbContext.Bookings.FirstOrDefaultAsync(b => b.UserId == userId && b.Id == bookingId);
    public async Task<IEnumerable<Booking>> GetUserBookings(Guid userId) 
    => await dbContext.Bookings.AsNoTracking().Where(b => b.UserId == userId).ToListAsync();
}