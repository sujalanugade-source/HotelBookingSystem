using HotelBookingSystem.Models;

namespace HotelBookingSystem.Data;

public static class DbSeeder
{
    public const string AdminUsername = "admin";
    public const string AdminPassword = "Admin@123";

    // ASP.NET Identity hash of Admin@123. Same value is in database/schema.sql.
    private const string AdminPasswordHash =
        "AQAAAAIAAYagAAAAECVTqZIv8x3mZ/QMMO4SSGjS3HqigGcWNbHDDeFeImW8Fs8Umo2qJbju16rcbUjaZQ==";

    public static void Seed(AppDbContext db)
    {
        if (db.Rooms.Any())
            return;

        db.Rooms.AddRange(
            new Room { Name = "Standard Single", Type = RoomTypes.Standard, PricePerNight = 2500, Capacity = 1, Description = "A quiet room with one bed, a desk, and a city view." },
            new Room { Name = "Standard Double", Type = RoomTypes.Standard, PricePerNight = 3500, Capacity = 2, Description = "A double room for two, with a compact sitting area." },
            new Room { Name = "Deluxe Garden", Type = RoomTypes.Deluxe, PricePerNight = 5200, Capacity = 2, Description = "A larger room looking onto the courtyard garden." },
            new Room { Name = "Deluxe Twin", Type = RoomTypes.Deluxe, PricePerNight = 5600, Capacity = 3, Description = "Two beds and a sofa, suited to a small family." },
            new Room { Name = "Family Suite", Type = RoomTypes.Suite, PricePerNight = 8900, Capacity = 4, Description = "A bedroom plus a living space, for up to four guests." },
            new Room { Name = "Royal Suite", Type = RoomTypes.Suite, PricePerNight = 14000, Capacity = 2, Description = "The top suite, with a separate lounge and a king bed." }
        );

        db.StaffUsers.Add(new StaffUser
        {
            Username = AdminUsername,
            PasswordHash = AdminPasswordHash
        });

        db.SaveChanges();
    }
}
