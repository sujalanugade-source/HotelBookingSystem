using System.ComponentModel.DataAnnotations;

namespace HotelBookingSystem.Models;

public class StaffUser
{
    public int Id { get; set; }

    [Required, MaxLength(40)]
    public string Username { get; set; } = "";

    [Required]
    public string PasswordHash { get; set; } = "";
}
