namespace CarRentalSystem.Core.DTOs;

public class BookingResponseDto
{
    public int Id { get; set; }

    public string BookingReferenceNumber { get; set; } = string.Empty;

    public string BookingStatus { get; set; } = string.Empty;

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public int TotalDays { get; set; }

    public decimal TotalCost { get; set; }
}