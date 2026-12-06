using CarRentalSystem.Core.Entities;

namespace CarRentalSystem.Core.Interfaces;

/// <summary>
/// Defines data access operations for feedback entities.
/// </summary>
public interface IFeedbackRepository
{
    /// <summary>
    /// Retrieves a feedback by identifier.
    /// </summary>
    /// <param name="id">
    /// Unique identifier of the feedback.
    /// </param>
    /// <returns>
    /// The feedback if found; otherwise null.
    /// </returns>
    Task<Feedback?> GetByIdAsync(int id);

    /// <summary>
    /// Retrieves all feedback records.
    /// </summary>
    /// <returns>
    /// Collection of feedback records.
    /// </returns>
    Task<IEnumerable<Feedback>> GetAllAsync();

    /// <summary>
    /// Retrieves feedback records for a specific car.
    /// </summary>
    /// <param name="carId">
    /// Unique identifier of the car.
    /// </param>
    /// <returns>
    /// Collection of feedback records.
    /// </returns>
    Task<IEnumerable<Feedback>> GetByCarIdAsync(int carId);

    /// <summary>
    /// Retrieves feedback records for a specific user.
    /// </summary>
    /// <param name="userId">
    /// Unique identifier of the user.
    /// </param>
    /// <returns>
    /// Collection of feedback records.
    /// </returns>
    Task<IEnumerable<Feedback>> GetByUserIdAsync(int userId);

    /// <summary>
    /// Adds a new feedback record.
    /// </summary>
    /// <param name="feedback">
    /// Feedback entity to add.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation.
    /// </returns>
    Task AddAsync(Feedback feedback);

    /// <summary>
    /// Updates an existing feedback record.
    /// </summary>
    /// <param name="feedback">
    /// Feedback entity to update.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation.
    /// </returns>
    Task UpdateAsync(Feedback feedback);

    /// <summary>
    /// Deletes a feedback record.
    /// </summary>
    /// <param name="id">
    /// Unique identifier of the feedback.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation.
    /// </returns>
    Task DeleteAsync(int id);

    /// <summary>
    /// Checks whether feedback already exists for a booking.
    /// </summary>
    /// <param name="bookingId">
    /// Booking identifier.
    /// </param>
    /// <returns>
    /// True if feedback exists.
    /// </returns>
    Task<bool> ExistsByBookingIdAsync(int bookingId);
}