namespace CarRentalSystem.Core.DTOs;

public class CalculateCostResponseDto
{
    public int CarId { get; set; }

    public decimal RentalPricePerDay { get; set; }

    public int TotalDays { get; set; }

    public decimal TotalCost { get; set; }
}