namespace CarRentalSystem.Core.DTOs;

public class PopularCarDto
{
    public int CarId { get; set; }

    public string Model { get; set; } = string.Empty;

    public int TotalBookings { get; set; }
}