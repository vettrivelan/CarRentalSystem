using CarRentalSystem.Core.Common;

namespace CarRentalSystem.Core.Entities;

public class Feedback : BaseEntity
{
    public int BookingId { get; set; }

    public int UserId { get; set; }

    public int CarId { get; set; }

    public Booking Booking { get; set; } = null!;

    public User User { get; set; } = null!;

    public Car Car { get; set; } = null!;

    public int Rating { get; set; }

    public string Comment { get; set; } = string.Empty;
}