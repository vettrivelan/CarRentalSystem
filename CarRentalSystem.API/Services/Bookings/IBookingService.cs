using CarRentalSystem.Core.DTOs;

namespace CarRentalSystem.Core.Interfaces;

/// <summary>
/// Provides booking related business operations.
/// </summary>
public interface IBookingService
{
    /// <summary>
    /// Retrieves all bookings.
    /// </summary>
    /// <returns>Collection of bookings.</returns>
    Task<IEnumerable<BookingSummaryDto>> GetAllBookingsAsync();

    /// <summary>
    /// Retrieves booking by identifier.
    /// </summary>
    /// <param name="id">Booking identifier.</param>
    /// <returns>Booking details if found.</returns>
    Task<BookingDetailDto> GetBookingByIdAsync(int id);

    /// <summary>
    /// Retrieves bookings for a specific user.
    /// </summary>
    /// <param name="userId">User identifier.</param>
    /// <returns>User bookings.</returns>
    Task<IEnumerable<MyBookingDto>> GetMyBookingsAsync(
        int userId);

    /// <summary>
    /// Creates a new booking.
    /// </summary>
    /// <param name="bookingDto">Booking details.</param>
    /// <param name="userId">User identifier.</param>
    /// <returns>Created booking information.</returns>
    Task<BookingResponseDto> AddBookingAsync(
        BookingDto bookingDto,
        int userId);

    /// <summary>
    /// Updates an existing booking.
    /// </summary>
    /// <param name="id">Booking identifier.</param>
    /// <param name="dto">Updated booking details.</param>
    Task UpdateBookingAsync(
        int id,
        BookingUpdateDto dto);

    /// <summary>
    /// Deletes a booking.
    /// </summary>
    /// <param name="id">Booking identifier.</param>
    Task DeleteBookingAsync(int id);

    /// <summary>
    /// Approves a booking.
    /// </summary>
    /// <param name="id">Booking identifier.</param>
    Task ApproveBookingAsync(int id);

    /// <summary>
    /// Rejects a booking.
    /// </summary>
    /// <param name="id">Booking identifier.</param>
    Task RejectBookingAsync(int id);

    /// <summary>
    /// Starts a rental.
    /// </summary>
    /// <param name="id">Booking identifier.</param>
    Task StartRentalAsync(int id);

    /// <summary>
    /// Completes a rental and returns the vehicle.
    /// </summary>
    /// <param name="id">Booking identifier.</param>
    Task ReturnCarAsync(int id);

    /// <summary>
    /// Calculates booking cost.
    /// </summary>
    /// <param name="dto">Cost calculation request.</param>
    /// <returns>Calculated booking cost.</returns>
    Task<CalculateCostResponseDto> CalculateCostAsync(
        CalculateCostDto dto);
}