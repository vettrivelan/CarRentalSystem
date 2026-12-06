using CarRentalSystem.Core.DTOs;

namespace CarRentalSystem.Core.Interfaces;

/// <summary>
/// Provides payment related business operations.
/// </summary>
public interface IPaymentService
{
    /// <summary>
    /// Creates a payment for a booking.
    /// </summary>
    /// <param name="dto">Payment creation request.</param>
    /// <returns>Created payment details.</returns>
    Task<PaymentResponseDto> CreatePaymentAsync(
        CreatePaymentDto dto);

    /// <summary>
    /// Retrieves all payments.
    /// </summary>
    /// <returns>List of payments.</returns>
    Task<IEnumerable<PaymentResponseDto>> GetAllPaymentsAsync();

    /// <summary>
    /// Retrieves payment by identifier.
    /// </summary>
    /// <param name="id">Payment identifier.</param>
    /// <returns>Payment details if found.</returns>
    Task<PaymentResponseDto?> GetPaymentByIdAsync(
        int id);

    /// <summary>
    /// Retrieves payment by booking identifier.
    /// </summary>
    /// <param name="bookingId">Booking identifier.</param>
    /// <returns>Payment details if found.</returns>
    Task<PaymentResponseDto?> GetPaymentByBookingIdAsync(
        int bookingId);

    /// <summary>
    /// Retrieves payments for a specific user.
    /// </summary>
    /// <param name="userId">User identifier.</param>
    /// <returns>User payment history.</returns>
    Task<IEnumerable<PaymentResponseDto>> GetMyPaymentsAsync(
        int userId);

    /// <summary>
    /// Deletes a payment.
    /// </summary>
    /// <param name="id">Payment identifier.</param>
    /// <returns>True if deleted successfully.</returns>
    Task<bool> DeletePaymentAsync(
        int id);
}