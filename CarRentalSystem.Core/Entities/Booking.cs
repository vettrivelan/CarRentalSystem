using CarRentalSystem.Core.Common;

namespace CarRentalSystem.Core.Entities;

public class Booking : BaseEntity
{
    public int UserId { get; set; }

    public User User { get; set; }

    public int CarId { get; set; }

    public Car Car { get; set; }

    public string BookingReferenceNumber { get; set; } = string.Empty;

    public string BookingStatus { get; set; } = "Pending";

    public string PickupLocation { get; set; } = string.Empty;

    public string DropoffLocation { get; set; } = string.Empty;

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public int TotalDays { get; set; }

    public decimal TotalCost { get; set; }

    public DateTime? RentalStartDate { get; set; }
    public DateTime? ReturnDate { get; set; }

    public Payment? Payment { get; set; }
}