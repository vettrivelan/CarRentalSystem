namespace CarRentalSystem.Core.DTOs;

public class CalculateCostDto
{
    public int CarId { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }
}