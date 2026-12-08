using System.ComponentModel.DataAnnotations;

namespace HotelBookingSystem.Models;

public class LoginVm
{
    [Required, MaxLength(40)]
    public string Username { get; set; } = "";

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = "";
}
