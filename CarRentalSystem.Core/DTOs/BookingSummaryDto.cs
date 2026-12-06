public class BookingSummaryDto
{
    public int Id { get; set; }

    public string BookingReferenceNumber { get; set; }
        = string.Empty;

    public string CustomerName { get; set; }
        = string.Empty;

    public string CarName { get; set; }
        = string.Empty;

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public decimal TotalCost { get; set; }

    public string BookingStatus { get; set; }
        = string.Empty;
}