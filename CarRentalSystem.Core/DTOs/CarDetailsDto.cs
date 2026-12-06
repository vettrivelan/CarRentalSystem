namespace CarRentalSystem.Core.DTOs;

public class CarDetailsDto
{
    public int Id { get; set; }

    public string Make { get; set; } = string.Empty;

    public string Model { get; set; } = string.Empty;

    public int Year { get; set; }

    public string FuelType { get; set; } = string.Empty;

    public string TransmissionType { get; set; } = string.Empty;

    public int SeatingCapacity { get; set; }

    public string RegistrationNumber { get; set; } = string.Empty;

    public string CarType { get; set; } = string.Empty;

    public decimal RentalPricePerDay { get; set; }

    public bool IsAvailable { get; set; }

    public string CurrentLocation { get; set; } = string.Empty;

    public string VehicleImageUrl { get; set; } = string.Empty;
}