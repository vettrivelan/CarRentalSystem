namespace CarRentalSystem.Core.DTOs;

public class BookingHistoryDto
{
    public int BookingId { get; set; }

    public string CarModel { get; set; } = string.Empty;

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public decimal TotalCost { get; set; }

    public string Status { get; set; } = string.Empty;
}