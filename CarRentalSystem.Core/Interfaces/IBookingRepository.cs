using CarRentalSystem.Core.DTOs;
using CarRentalSystem.Core.Entities;

namespace CarRentalSystem.Core.Interfaces;

/// <summary>
/// Provides booking repository operations.
/// </summary>
public interface IBookingRepository
{
    /// <summary>
    /// Retrieves a booking by identifier.
    /// </summary>
    /// <param name="id">Booking identifier.</param>
    /// <returns>Booking if found.</returns>
    Task<Booking?> GetByIdAsync(int id);

    /// <summary>
    /// Retrieves all bookings.
    /// </summary>
    /// <returns>Collection of bookings.</returns>
    Task<IEnumerable<Booking>> GetAllAsync();

    /// <summary>
    /// Retrieves bookings for a specific user.
    /// </summary>
    /// <param name="userId">User identifier.</param>
    /// <returns>User bookings.</returns>
    Task<IEnumerable<MyBookingDto>> GetByUserIdAsync(
        int userId);

    /// <summary>
    /// Adds a new booking.
    /// </summary>
    /// <param name="booking">Booking entity.</param>
    Task AddAsync(Booking booking);

    /// <summary>
    /// Updates an existing booking.
    /// </summary>
    /// <param name="booking">Booking entity.</param>
    Task UpdateAsync(Booking booking);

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
    /// Checks whether a booking overlaps with existing bookings.
    /// </summary>
    /// <param name="carId">Car identifier.</param>
    /// <param name="startDate">Rental start date.</param>
    /// <param name="endDate">Rental end date.</param>
    /// <returns>True if overlap exists.</returns>
    Task<bool> HasOverlappingBookingAsync(
        int carId,
        DateTime startDate,
        DateTime endDate,
        int? excludeBookingId = null);

    /// <summary>
    /// Deletes a booking.
    /// </summary>
    /// <param name="id">Booking identifier.</param>
    Task DeleteAsync(int id);
}