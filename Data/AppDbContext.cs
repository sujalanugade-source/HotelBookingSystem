using HotelBookingSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingSystem.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<StaffUser> StaffUsers => Set<StaffUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Room>(e =>
        {
            e.Property(r => r.Name).HasMaxLength(80).IsRequired();
            e.Property(r => r.Type).HasMaxLength(20).IsRequired();
            e.Property(r => r.PricePerNight).HasPrecision(10, 2);
            e.Property(r => r.Description).HasMaxLength(400);
        });

        modelBuilder.Entity<Booking>(e =>
        {
            e.Property(b => b.GuestName).HasMaxLength(80).IsRequired();
            e.Property(b => b.Email).HasMaxLength(120).IsRequired();
            e.Property(b => b.Phone).HasMaxLength(20).IsRequired();
            e.Property(b => b.Status).HasMaxLength(20).IsRequired();
            e.Property(b => b.Reference).HasMaxLength(12).IsRequired();
            e.Property(b => b.TotalAmount).HasPrecision(10, 2);
            e.HasIndex(b => b.Reference).IsUnique();
            e.HasOne(b => b.Room)
                .WithMany(r => r.Bookings)
                .HasForeignKey(b => b.RoomId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<StaffUser>(e =>
        {
            e.Property(u => u.Username).HasMaxLength(40).IsRequired();
            e.HasIndex(u => u.Username).IsUnique();
        });
    }
}
