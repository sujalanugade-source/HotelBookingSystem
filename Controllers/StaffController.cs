using HotelBookingSystem.Data;
using HotelBookingSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingSystem.Controllers;

[Authorize]
public class StaffController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Rooms()
    {
        var rooms = await db.Rooms.OrderBy(r => r.PricePerNight).ToListAsync();
        return View(rooms);
    }

    [HttpGet]
    public IActionResult CreateRoom()
    {
        return View("RoomForm", new Room { IsActive = true, Type = RoomTypes.Standard, Capacity = 2 });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateRoom([Bind("Name,Type,PricePerNight,Capacity,Description,IsActive")] Room room)
    {
        if (!RoomTypes.All.Contains(room.Type))
            ModelState.AddModelError(nameof(room.Type), "Pick Standard, Deluxe, or Suite.");
        if (!ModelState.IsValid)
            return View("RoomForm", room);

        db.Rooms.Add(room);
        await db.SaveChangesAsync();
        TempData["Message"] = "Room added.";
        return RedirectToAction(nameof(Rooms));
    }

    [HttpGet]
    public async Task<IActionResult> EditRoom(int id)
    {
        var room = await db.Rooms.FindAsync(id);
        if (room == null)
            return NotFound();
        return View("RoomForm", room);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditRoom(int id, [Bind("Id,Name,Type,PricePerNight,Capacity,Description,IsActive")] Room input)
    {
        if (id != input.Id)
            return BadRequest();
        if (!RoomTypes.All.Contains(input.Type))
            ModelState.AddModelError(nameof(input.Type), "Pick Standard, Deluxe, or Suite.");
        if (!ModelState.IsValid)
            return View("RoomForm", input);

        var room = await db.Rooms.FindAsync(id);
        if (room == null)
            return NotFound();

        room.Name = input.Name;
        room.Type = input.Type;
        room.PricePerNight = input.PricePerNight;
        room.Capacity = input.Capacity;
        room.Description = input.Description;
        room.IsActive = input.IsActive;
        await db.SaveChangesAsync();
        TempData["Message"] = "Room saved.";
        return RedirectToAction(nameof(Rooms));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeactivateRoom(int id)
    {
        var room = await db.Rooms.FindAsync(id);
        if (room == null)
            return NotFound();
        room.IsActive = false;
        await db.SaveChangesAsync();
        TempData["Message"] = "Room deactivated. It will not show up for new bookings.";
        return RedirectToAction(nameof(Rooms));
    }

    public async Task<IActionResult> Bookings()
    {
        var list = await db.Bookings
            .Include(b => b.Room)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();
        return View(list);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelBooking(int id)
    {
        var booking = await db.Bookings.FindAsync(id);
        if (booking == null)
            return NotFound();
        if (booking.Status == BookingStatus.Confirmed)
        {
            booking.Status = BookingStatus.Cancelled;
            await db.SaveChangesAsync();
            TempData["Message"] = $"Booking {booking.Reference} cancelled. The room is free for those dates.";
        }
        return RedirectToAction(nameof(Bookings));
    }
}
