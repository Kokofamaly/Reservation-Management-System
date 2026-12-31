using Microsoft.EntityFrameworkCore;
using Data.Models;
using Data.Models.Enums;
using Data;
using Dto;

namespace Services;

public class BookingService(ILogger<BookingService> logger, AppDbContext dbContext, RoomService roomService)
{
    public async Task<BookingServiceResponse> CreateBooking(CreateBookingDto bookingDto, Guid userId)
    {
        var now = DateTimeOffset.UtcNow;

        var booking = new Booking
        {
            RoomId = bookingDto.RoomId,
            UserId = userId,
            Status = BookingStatus.Pending,
            StartAt = bookingDto.StartAt,
            EndAt = bookingDto.EndAt,
            CreatedAt = now,
            ConfirmationDeadline = now.AddMinutes(5)
        };
        
        if(booking.StartAt >= booking.EndAt) 
            return new BookingServiceResponse{ Booking = booking, Response = BookingServiceResponseEnum.InvalidTimeframe};
        if(now >= booking.StartAt) 
            return new BookingServiceResponse{ Booking = booking, Response = BookingServiceResponseEnum.InvalidTimeframe};

        // concurrency control
        await using var transaction = await dbContext.Database.BeginTransactionAsync();

        logger.LogDebug("Booking transaction was begun. Id: {id}", transaction.TransactionId);

        await dbContext.Database.ExecuteSqlInterpolatedAsync(
            $"SELECT \"Id\" FROM \"Rooms\" WHERE \"Id\" = {booking.RoomId} FOR UPDATE");
        
        logger.LogDebug("Room {roomId} was locked for updates.", booking.RoomId);

        var room = await dbContext.Rooms.FirstOrDefaultAsync(r => r.Id == booking.RoomId);

        if(room == null) return new BookingServiceResponse{ Booking = booking, Response = BookingServiceResponseEnum.RoomNotFound};
        if(!room.IsActive) return new BookingServiceResponse{ Booking = booking, Response = BookingServiceResponseEnum.RoomIsInactive};
        
        var isAvailable = await roomService.IsAvailable(room.Id, booking.StartAt, booking.EndAt);

        if(!isAvailable) return new BookingServiceResponse{ Booking = booking, Response = BookingServiceResponseEnum.RoomUnavailable};
        
        var notification = new Notification
        {
            EventType = "Booking-Created",
            Message = $"User {booking.UserId} created booking {booking.Id} for room #{booking.RoomId} on {booking.StartAt}-{booking.EndAt}. Confirm booking until {booking.ConfirmationDeadline}",
            CreatedAt = now
        };

        await dbContext.Bookings.AddAsync(booking);
        logger.LogInformation("Booking-{id} was added to database.", booking.Id);

        await dbContext.Notifications.AddAsync(notification);
        logger.LogInformation("Notification-{id} was added to database.", notification.Id);

        await dbContext.SaveChangesAsync();
        await transaction.CommitAsync();

        logger.LogDebug("Transaction was commited. Id: {id}", transaction.TransactionId);

        return new BookingServiceResponse{ Booking = booking, Response = BookingServiceResponseEnum.Created};
    }

    public async Task<BookingServiceResponse> ConfirmBooking(Guid bookingId, Guid userId)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync();

        logger.LogDebug("Booking transaction was begun. Id: {id}", transaction.TransactionId);

        var roomId = await 
        dbContext
        .Bookings
        .AsNoTracking()
        .Where(b => 
            b.Id == bookingId 
            && b.UserId == userId)
        .Select(b => 
            (int?)b.RoomId)
        .SingleOrDefaultAsync();

        if (!roomId.HasValue)
            return new BookingServiceResponse{ Response = BookingServiceResponseEnum.FailedToUpdate };
    
        await dbContext.Database.ExecuteSqlInterpolatedAsync(
            $"SELECT \"Id\" FROM \"Rooms\" WHERE \"Id\" = {roomId.Value} FOR UPDATE");

        var now = DateTimeOffset.UtcNow;

        var updated = 
        await dbContext
        .Bookings
        .Where(b => 
            b.Id == bookingId 
            && b.Status == BookingStatus.Pending 
            && b.ConfirmationDeadline > now 
            && b.UserId == userId)
        .ExecuteUpdateAsync(setter => 
            setter.SetProperty(b => 
                b.Status, 
                BookingStatus.Confirmed));

        if(updated == 0) 
        return new BookingServiceResponse{Response = BookingServiceResponseEnum.FailedToUpdate};

        var booking = await dbContext.Bookings.AsNoTracking().FirstOrDefaultAsync(b => b.Id == bookingId);
        var notification = new Notification
        {
            EventType = "Booking-Confirmed",
            Message = $"User {booking!.UserId} confirmed booking {booking.Id} for room #{booking.RoomId} on {booking.StartAt}-{booking.EndAt}.",
            CreatedAt = DateTimeOffset.UtcNow
        };

        await dbContext.Notifications.AddAsync(notification);
        logger.LogInformation("Notification-{id} was added to database.", notification.Id);

        await dbContext.SaveChangesAsync();
        await transaction.CommitAsync();

        logger.LogDebug("Transaction was commited. Id: {id}", transaction.TransactionId);

        return new BookingServiceResponse{ Booking = booking, Response = BookingServiceResponseEnum.Updated};
        
    }

    public async Task<BookingServiceResponse> CancelBooking(Guid bookingId, Guid userId)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync();

        logger.LogDebug("Booking transaction was begun. Id: {id}", transaction.TransactionId);

        var roomId = await 
        dbContext
        .Bookings
        .AsNoTracking()
        .Where(b => 
            b.Id == bookingId 
            && b.UserId == userId)
        .Select(b => 
            (int?)b.RoomId)
        .SingleOrDefaultAsync();

        if (!roomId.HasValue)
            return new BookingServiceResponse{ Response = BookingServiceResponseEnum.FailedToUpdate };
    
        await dbContext.Database.ExecuteSqlInterpolatedAsync(
            $"SELECT \"Id\" FROM \"Rooms\" WHERE \"Id\" = {roomId.Value} FOR UPDATE");

        var updated = 
        await dbContext
        .Bookings
        .Where(b => 
            b.Id == bookingId && b.UserId == userId 
            && (
                b.Status == BookingStatus.Pending 
                || b.Status == BookingStatus.Confirmed
                ))
        .ExecuteUpdateAsync(setter => 
            setter.SetProperty(b => 
                b.Status, 
                BookingStatus.Canceled));

        if(updated == 0) 
            return new BookingServiceResponse{Response = BookingServiceResponseEnum.FailedToUpdate};

        var booking = await dbContext.Bookings.AsNoTracking().FirstOrDefaultAsync(b => b.Id == bookingId);

        var notification = new Notification
        {
            EventType = "Booking-Canceled",
            Message = $"User {booking!.UserId} canceled booking {booking.Id} for room #{booking.RoomId} on {booking.StartAt}-{booking.EndAt}.",
            CreatedAt = DateTimeOffset.UtcNow
        };

        await dbContext.Notifications.AddAsync(notification);
        logger.LogInformation("Notification-{id} was added to database.", notification.Id);

        await dbContext.SaveChangesAsync();
        await transaction.CommitAsync();

        logger.LogDebug("Transaction was commited. Id: {id}", transaction.TransactionId);

        return new BookingServiceResponse{ Booking = booking, Response = BookingServiceResponseEnum.Updated};
    }

    public async Task<Booking?> GetBooking(Guid bookingId, Guid userId) 
    => await dbContext.Bookings.FirstOrDefaultAsync(b => b.UserId == userId && b.Id == bookingId);
    public async Task<IEnumerable<Booking>> GetUserBookings(Guid userId) 
    => await dbContext.Bookings.AsNoTracking().Where(b => b.UserId == userId).ToListAsync();

    public async Task<IEnumerable<Booking>> GetBookingsForRoom(int roomId)
    => await dbContext.Bookings.AsNoTracking().Where(b => b.RoomId == roomId).ToListAsync();
}