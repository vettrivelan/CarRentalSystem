using CarRentalSystem.Core.Entities;

namespace CarRentalSystem.Core.Interfaces;

/// <summary>
/// Provides payment repository operations.
/// </summary>
public interface IPaymentRepository
{
    /// <summary>
    /// Retrieves payment by identifier.
    /// </summary>
    /// <param name="id">Payment identifier.</param>
    /// <returns>Payment if found.</returns>
    Task<Payment?> GetByIdAsync(int id);

    /// <summary>
    /// Retrieves all payments.
    /// </summary>
    /// <returns>Collection of payments.</returns>
    Task<IEnumerable<Payment>> GetAllAsync();

    /// <summary>
    /// Retrieves payment by booking identifier.
    /// </summary>
    /// <param name="bookingId">Booking identifier.</param>
    /// <returns>Payment if found.</returns>
    Task<Payment?> GetByBookingIdAsync(int bookingId);

    /// <summary>
    /// Adds a new payment.
    /// </summary>
    /// <param name="payment">Payment entity.</param>
    Task AddAsync(Payment payment);

    /// <summary>
    /// Updates an existing payment.
    /// </summary>
    /// <param name="payment">Payment entity.</param>
    Task UpdateAsync(Payment payment);

    /// <summary>
    /// Retrieves payments for a specific user.
    /// </summary>
    /// <param name="userId">User identifier.</param>
    /// <returns>User payments.</returns>
    Task<IEnumerable<Payment>> GetPaymentsByUserIdAsync(int userId);

    /// <summary>
    /// Deletes a payment.
    /// </summary>
    /// <param name="id">Payment identifier.</param>
    Task DeleteAsync(int id);
}