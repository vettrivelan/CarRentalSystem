namespace CarRentalSystem.Core.DTOs;

public class MaintenanceDto
{
    public int Id { get; set; }

    public int CarId { get; set; }

    public string ServiceType { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string ServiceProvider { get; set; } = string.Empty;

    public DateTime ServiceDate { get; set; }

    public decimal Cost { get; set; }

    public DateTime? NextServiceDate { get; set; }

    public DateTime CreatedAt { get; set; }
}