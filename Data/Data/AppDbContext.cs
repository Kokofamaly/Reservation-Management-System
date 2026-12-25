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

        modelBuilder.Entity<User>().Property(u => u.Name).IsRequired();
        modelBuilder.Entity<User>().Property(u => u.Email).IsRequired();
        modelBuilder.Entity<User>().Property(u => u.HashedPassword).IsRequired();
        modelBuilder.Entity<User>().Property(u => u.Role).IsRequired();


        modelBuilder.Entity<Booking>().HasIndex(b => new {b.Id, b.UserId, b.Status});
        modelBuilder.Entity<Booking>().HasIndex(b => new {b.Id, b.UserId});
        modelBuilder.Entity<Booking>().HasIndex(b => b.RoomId);

        modelBuilder.Entity<Booking>().Property(b => b.RoomId).IsRequired();
        modelBuilder.Entity<Booking>().Property(b => b.StartAt).IsRequired();
        modelBuilder.Entity<Booking>().Property(b => b.EndAt).IsRequired();
        modelBuilder.Entity<Booking>().Property(b => b.CreatedAt).IsRequired();
        modelBuilder.Entity<Booking>().Property(b => b.ConfirmationDeadline).IsRequired();
        modelBuilder.Entity<Booking>().Property(b => b.Status).IsRequired();
        modelBuilder.Entity<Booking>().Property(b => b.UserId).IsRequired();


        modelBuilder.Entity<Room>().Property(r => r.Name).IsRequired();
        modelBuilder.Entity<Room>().Property(r => r.Location).IsRequired();
        modelBuilder.Entity<Room>().Property(r => r.Capacity).IsRequired();
        modelBuilder.Entity<Room>().Property(r => r.IsActive).IsRequired();
    }
}