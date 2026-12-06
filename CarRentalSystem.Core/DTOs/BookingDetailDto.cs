public class BookingDetailDto
{
    public int Id { get; set; }

    public string BookingReferenceNumber { get; set; } = string.Empty;

    public string CustomerName { get; set; } = string.Empty;

    public string CustomerEmail { get; set; } = string.Empty;

    public string CarName { get; set; } = string.Empty;

    public string BookingStatus { get; set; } = string.Empty;

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public int TotalDays { get; set; }

    public decimal TotalCost { get; set; }

    public DateTime? RentalStartDate { get; set; }

    public DateTime? ReturnDate { get; set; }
}