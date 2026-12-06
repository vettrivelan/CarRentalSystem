using CarRentalSystem.Core.Common;

namespace CarRentalSystem.Core.Entities;

public class Car : BaseEntity
{
    public string Make { get; set; } = string.Empty;

    public string Model { get; set; } = string.Empty;

    public int Year { get; set; }

    public string FuelType { get; set; } = string.Empty;

    public string TransmissionType { get; set; } = string.Empty;

    public int SeatingCapacity { get; set; }

    public string RegistrationNumber { get; set; } = string.Empty;

    public string CarType { get; set; } = string.Empty;

    public decimal RentalPricePerDay { get; set; }

    public bool IsAvailable { get; set; } = true;

    public string CurrentLocation { get; set; } = string.Empty;

    public string VehicleImageUrl { get; set; } = string.Empty;

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();

    public ICollection<MaintenanceRecord> MaintenanceRecords { get; set; }
        = new List<MaintenanceRecord>();
}