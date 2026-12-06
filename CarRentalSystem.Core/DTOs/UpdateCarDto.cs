using System.ComponentModel.DataAnnotations;

namespace CarRentalSystem.Core.DTOs;

public class UpdateCarDto
{
    [Required]
    public string Make { get; set; } = string.Empty;

    [Required]
    public string Model { get; set; } = string.Empty;

    [Range(2000, 2100)]
    public int Year { get; set; }

    [Required]
    public string FuelType { get; set; } = string.Empty;

    [Required]
    public string TransmissionType { get; set; } = string.Empty;

    [Range(1, 20)]
    public int SeatingCapacity { get; set; }

    [Required]
    public string RegistrationNumber { get; set; } = string.Empty;

    [Required]
    public string CarType { get; set; } = string.Empty;

    [Range(1, 100000)]
    public decimal RentalPricePerDay { get; set; }

    public bool IsAvailable { get; set; }

    [Required]
    public string CurrentLocation { get; set; } = string.Empty;

    public string VehicleImageUrl { get; set; } = string.Empty;
}