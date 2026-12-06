namespace CarRentalSystem.Core.DTOs;

public class DashboardSummaryDto
{
    public int TotalUsers { get; set; }
    public int TotalCars { get; set; }
    public int TotalBookings { get; set; }
    public decimal TotalRevenue { get; set; }
    public int AvailableCars { get; set; }
    public int ActiveBookings { get; set; }
    public int CompletedBookings { get; set; }
    public int CancelledBookings { get; set; }
}