namespace CarRentalSystem.Core.DTOs;

public class CarListDto
{
    public int Id { get; set; }

    public string Make { get; set; } = string.Empty;

    public string Model { get; set; } = string.Empty;

    public int Year { get; set; }

    public decimal RentalPricePerDay { get; set; }

    public bool IsAvailable { get; set; }

    public string CurrentLocation { get; set; } = string.Empty;

    public string VehicleImageUrl { get; set; } = string.Empty;
}