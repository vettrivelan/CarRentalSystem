namespace CarRentalSystem.Core.DTOs;

public class CarAvailabilitySummaryDto
{
    public string AvailabilityStatus { get; set; } = string.Empty;
    public int TotalCars { get; set; }
}