using CarRentalSystem.Core.Common;

namespace CarRentalSystem.Core.Entities;

public class MaintenanceRecord : BaseEntity
{
    public int CarId { get; set; }

    public Car Car { get; set; } = null!;

    public string ServiceType { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string ServiceProvider { get; set; } = string.Empty;

    public DateTime ServiceDate { get; set; }

    public decimal Cost { get; set; }

    public DateTime? NextServiceDate { get; set; }
}