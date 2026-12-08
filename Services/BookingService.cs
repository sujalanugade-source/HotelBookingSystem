using HotelBookingSystem.Data;
using HotelBookingSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingSystem.Services;

public class BookingService(AppDbContext db)
{
    public string? ValidateStay(DateOnly checkIn, DateOnly checkOut, int guests)
    {
        if (checkOut <= checkIn)
            return "Check-out must be after check-in.";
        if (guests < 1 || guests > 10)
            return "Guest count must be between 1 and 10.";
        return null;
    }

    public int Nights(DateOnly checkIn, DateOnly checkOut) => checkOut.DayNumber - checkIn.DayNumber;

    public async Task<List<Room>> FindAvailable(DateOnly checkIn, DateOnly checkOut, int guests)
    {
        var bookedIds = await db.Bookings
            .Where(b => b.Status != BookingStatus.Cancelled && b.CheckIn < checkOut && b.CheckOut > checkIn)
            .Select(b => b.RoomId)
            .Distinct()
            .ToListAsync();

        return await db.Rooms
            .Where(r => r.IsActive && r.Capacity >= guests && !bookedIds.Contains(r.Id))
            .OrderBy(r => r.PricePerNight)
            .ToListAsync();
    }

    public async Task<(Booking? Booking, string? Error)> Create(BookVm input)
    {
        var stayError = ValidateStay(input.CheckIn, input.CheckOut, input.Guests);
        if (stayError != null)
            return (null, stayError);

        var room = await db.Rooms.FirstOrDefaultAsync(r => r.Id == input.RoomId && r.IsActive);
        if (room == null)
            return (null, "That room is not available.");
        if (input.Guests > room.Capacity)
            return (null, $"This room sleeps {room.Capacity}.");

        var overlap = await db.Bookings.AnyAsync(b =>
            b.RoomId == room.Id &&
            b.Status != BookingStatus.Cancelled &&
            b.CheckIn < input.CheckOut &&
            b.CheckOut > input.CheckIn);
        if (overlap)
            return (null, "This room is already booked for those dates.");

        var booking = new Booking
        {
            RoomId = room.Id,
            GuestName = input.GuestName.Trim(),
            Email = input.Email.Trim(),
            Phone = input.Phone.Trim(),
            CheckIn = input.CheckIn,
            CheckOut = input.CheckOut,
            Guests = input.Guests,
            TotalAmount = Nights(input.CheckIn, input.CheckOut) * room.PricePerNight,
            Status = BookingStatus.Confirmed,
            Reference = "RV" + Guid.NewGuid().ToString("N")[..6].ToUpperInvariant(),
            CreatedAt = DateTime.UtcNow
        };

        db.Bookings.Add(booking);
        await db.SaveChangesAsync();
        booking.Room = room;
        return (booking, null);
    }
}
