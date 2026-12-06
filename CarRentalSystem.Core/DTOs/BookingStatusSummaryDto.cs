namespace CarRentalSystem.Core.DTOs;

public class BookingStatusSummaryDto
{
    public string BookingStatus { get; set; }
        = string.Empty;

    public int TotalBookings { get; set; }
}