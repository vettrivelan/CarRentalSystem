// CarPopularityDto.cs

namespace CarRentalSystem.Core.DTOs;

public class CarPopularityDto
{
    public int CarId { get; set; }

    public string Make { get; set; } = string.Empty;

    public string Model { get; set; } = string.Empty;

    public int BookingCount { get; set; }
}