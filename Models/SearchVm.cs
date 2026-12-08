using System.ComponentModel.DataAnnotations;

namespace HotelBookingSystem.Models;

public class SearchVm
{
    [Required]
    public DateOnly CheckIn { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddDays(1));

    [Required]
    public DateOnly CheckOut { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddDays(2));

    [Range(1, 10)]
    public int Guests { get; set; } = 2;
}
