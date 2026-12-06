namespace CarRentalSystem.Core.DTOs.Reports;

public class CarProfitabilityDto
{
    public int CarId { get; set; }

    public string Make { get; set; } = string.Empty;

    public string Model { get; set; } = string.Empty;

    public int TotalBookings { get; set; }

    public decimal TotalRevenue { get; set; }
}