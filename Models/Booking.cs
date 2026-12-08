using System.ComponentModel.DataAnnotations;

namespace HotelBookingSystem.Models;

public class Booking
{
    public int Id { get; set; }

    public int RoomId { get; set; }
    public Room? Room { get; set; }

    [Required, MaxLength(80)]
    public string GuestName { get; set; } = "";

    [Required, EmailAddress, MaxLength(120)]
    public string Email { get; set; } = "";

    [Required, MaxLength(20)]
    public string Phone { get; set; } = "";

    public DateOnly CheckIn { get; set; }
    public DateOnly CheckOut { get; set; }

    [Range(1, 10)]
    public int Guests { get; set; }

    public decimal TotalAmount { get; set; }

    [MaxLength(20)]
    public string Status { get; set; } = BookingStatus.Confirmed;

    [MaxLength(12)]
    public string Reference { get; set; } = "";

    public DateTime CreatedAt { get; set; }
}

public static class BookingStatus
{
    public const string Confirmed = "Confirmed";
    public const string Cancelled = "Cancelled";
}
