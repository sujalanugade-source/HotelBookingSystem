using System.ComponentModel.DataAnnotations;

namespace HotelBookingSystem.Models;

public class BookVm
{
    public int RoomId { get; set; }
    public string RoomName { get; set; } = "";
    public string RoomType { get; set; } = "";
    public decimal PricePerNight { get; set; }
    public int Capacity { get; set; }

    public DateOnly CheckIn { get; set; }
    public DateOnly CheckOut { get; set; }

    [Range(1, 10)]
    public int Guests { get; set; }

    public int Nights { get; set; }
    public decimal Total { get; set; }

    [Required, MaxLength(80), Display(Name = "Guest name")]
    public string GuestName { get; set; } = "";

    [Required, EmailAddress, MaxLength(120)]
    public string Email { get; set; } = "";

    [Required, MaxLength(20), RegularExpression(@"^[0-9+\-\s]{7,20}$", ErrorMessage = "Enter a valid phone number.")]
    public string Phone { get; set; } = "";
}
