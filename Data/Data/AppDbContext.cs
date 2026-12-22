using Microsoft.EntityFrameworkCore;
using Data.Models;

namespace Data;
public class AppDbContext : DbContext {

    public DbSet<User> Users { get; set; }
    public DbSet<Booking> Bookings { get; set; }
    public DbSet<Room> Rooms { get; set; }
    public DbSet<Notification> Notifications { get; set; }

    public AppDbContext() { }
    public AppDbContext(DbContextOptions<AppDbContext> options) : base (options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();

        modelBuilder.Entity<Booking>().HasIndex(b => new {b.Id, b.UserId, b.Status});
        modelBuilder.Entity<Booking>().HasIndex(b => new {b.Id, b.UserId});
        modelBuilder.Entity<Booking>().HasIndex(b => b.RoomId);
    }
}