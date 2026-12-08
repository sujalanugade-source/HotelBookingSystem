using HotelBookingSystem.Data;
using HotelBookingSystem.Models;
using HotelBookingSystem.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingSystem.Controllers;

public class RoomsController(AppDbContext db, BookingService bookings) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(DateOnly checkIn, DateOnly checkOut, int guests = 2)
    {
        var search = new SearchVm { CheckIn = checkIn, CheckOut = checkOut, Guests = guests };
        if (checkIn == default || checkOut == default)
            return RedirectToAction("Index", "Home");

        var error = bookings.ValidateStay(checkIn, checkOut, guests);
        ViewBag.Error = error;
        ViewBag.Nights = error == null ? bookings.Nights(checkIn, checkOut) : 0;

        var rooms = error == null
            ? await bookings.FindAvailable(checkIn, checkOut, guests)
            : new List<Room>();

        ViewBag.Search = search;
        return View(rooms);
    }

    [HttpGet]
    public async Task<IActionResult> Book(int id, DateOnly checkIn, DateOnly checkOut, int guests = 2)
    {
        var stayError = bookings.ValidateStay(checkIn, checkOut, guests);
        if (stayError != null)
        {
            TempData["Error"] = stayError;
            return RedirectToAction("Index", "Home");
        }

        var room = await db.Rooms.FirstOrDefaultAsync(r => r.Id == id && r.IsActive);
        if (room == null)
            return NotFound();
        if (guests > room.Capacity)
        {
            TempData["Error"] = $"This room sleeps {room.Capacity}.";
            return RedirectToAction(nameof(Index), new { checkIn, checkOut, guests });
        }

        return View(ToVm(room, checkIn, checkOut, guests));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Book(BookVm vm)
    {
        var room = await db.Rooms.FirstOrDefaultAsync(r => r.Id == vm.RoomId && r.IsActive);
        if (room == null)
            return NotFound();

        FillStay(vm, room);

        if (!ModelState.IsValid)
            return View(vm);

        var (booking, error) = await bookings.Create(vm);
        if (booking == null)
        {
            ModelState.AddModelError(string.Empty, error ?? "Could not save the booking.");
            return View(vm);
        }

        return RedirectToAction(nameof(Confirmed), new { reference = booking.Reference });
    }

    [HttpGet]
    public async Task<IActionResult> Confirmed(string reference)
    {
        var booking = await db.Bookings
            .Include(b => b.Room)
            .FirstOrDefaultAsync(b => b.Reference == reference);
        if (booking == null)
            return NotFound();
        return View(booking);
    }

    private BookVm ToVm(Room room, DateOnly checkIn, DateOnly checkOut, int guests)
    {
        var vm = new BookVm
        {
            RoomId = room.Id,
            CheckIn = checkIn,
            CheckOut = checkOut,
            Guests = guests
        };
        FillStay(vm, room);
        return vm;
    }

    private void FillStay(BookVm vm, Room room)
    {
        vm.RoomName = room.Name;
        vm.RoomType = room.Type;
        vm.PricePerNight = room.PricePerNight;
        vm.Capacity = room.Capacity;
        vm.Nights = vm.CheckOut > vm.CheckIn ? bookings.Nights(vm.CheckIn, vm.CheckOut) : 0;
        vm.Total = vm.Nights * room.PricePerNight;
    }
}
