namespace CarRentalSystem.Core.DTOs;

public class MarkPaymentPaidDto
{
    public string PaymentMethod { get; set; } = string.Empty;

    public string TransactionReference { get; set; } = string.Empty;
}