using CarRentalSystem.Core.Common;

namespace CarRentalSystem.Core.Entities;

public class Payment : BaseEntity
{
    public int BookingId { get; set; }

    public Booking Booking { get; set; } = null!;

    public decimal Amount { get; set; }

    public string PaymentMethod { get; set; } = string.Empty;

    public string PaymentStatus { get; set; } = "Pending";

    public string TransactionId { get; set; } = string.Empty;

    public string InvoiceNumber { get; set; } = string.Empty;

    public decimal RefundAmount { get; set; }
}