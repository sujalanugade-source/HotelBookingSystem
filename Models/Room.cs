using System.ComponentModel.DataAnnotations;

namespace HotelBookingSystem.Models;

public class Room
{
    public int Id { get; set; }

    [Required, MaxLength(80)]
    public string Name { get; set; } = "";

    [Required, MaxLength(20)]
    public string Type { get; set; } = RoomTypes.Standard;

    [Range(1, 100000)]
    public decimal PricePerNight { get; set; }

    [Range(1, 10)]
    public int Capacity { get; set; }

    [MaxLength(400)]
    public string Description { get; set; } = "";

    public bool IsActive { get; set; } = true;

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}

public static class RoomTypes
{
    public const string Standard = "Standard";
    public const string Deluxe = "Deluxe";
    public const string Suite = "Suite";

    public static readonly string[] All = [Standard, Deluxe, Suite];
}
