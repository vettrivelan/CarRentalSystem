public class PaymentResponseDto
{
    public int PaymentId { get; set; }

    public int BookingId { get; set; }

    public decimal Amount { get; set; }

    public string PaymentMethod { get; set; } = string.Empty;

    public string PaymentStatus { get; set; } = string.Empty;

    public string TransactionId { get; set; } = string.Empty;

    public string InvoiceNumber { get; set; } = string.Empty;

    public decimal RefundAmount { get; set; }

    public DateTime CreatedDate { get; set; }
}