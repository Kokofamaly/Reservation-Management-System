using Microsoft.EntityFrameworkCore;
using Models;
using MyProject.Data;

namespace Services;

public class BookingService(AppDbContext dbContext)
{
    public async Task CreateBooking(Booking booking) 
    => await dbContext.Bookings.AddAsync(booking);

    public async Task ConfirmBooking(Guid bookingId)
    {
        await dbContext.Bookings.Where(b => b.Id == bookingId && b.Status == BookingStatus.Pending).ExecuteUpdateAsync(setter => setter.SetProperty(b => b.Status, BookingStatus.Confirmed));
    }

    public async Task CancelBooking(Guid bookingId)
    {
        await dbContext.Bookings.Where(b => b.Id == bookingId && b.Status == BookingStatus.Pending).ExecuteUpdateAsync(setter => setter.SetProperty(b => b.Status, BookingStatus.Canceled));
    }

    public async Task<Booking?> GetBooking(Guid bookingId, Guid userId) 
    => await dbContext.Bookings.FirstOrDefaultAsync(b => b.UserId == userId && b.Id == bookingId);
    public async Task<IEnumerable<Booking>> GetUserBookings(Guid userId) 
    => await dbContext.Bookings.Where(b => b.UserId == userId).ToListAsync();
}