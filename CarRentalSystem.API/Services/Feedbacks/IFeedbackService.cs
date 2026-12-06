using CarRentalSystem.Core.DTOs;

namespace CarRentalSystem.Core.Interfaces;

/// <summary>
/// Defines feedback-related business operations.
/// </summary>
public interface IFeedbackService
{
    /// <summary>
    /// Creates feedback for a completed booking.
    /// </summary>
    /// <param name="dto">
    /// Feedback details including booking identifier, rating, and comment.
    /// </param>
    /// <returns>
    /// Returns the created feedback.
    /// </returns>
    Task<FeedbackResponseDto> CreateFeedbackAsync(
        CreateFeedbackDto dto);

    /// <summary>
    /// Retrieves all feedback records.
    /// </summary>
    /// <returns>
    /// Returns all feedback records in the system.
    /// </returns>
    Task<IEnumerable<FeedbackResponseDto>>
        GetAllFeedbacksAsync();

    /// <summary>
    /// Retrieves feedback records for a specific car.
    /// </summary>
    /// <param name="carId">
    /// Unique identifier of the car.
    /// </param>
    /// <returns>
    /// Returns all feedback associated with the specified car.
    /// </returns>
    Task<IEnumerable<FeedbackResponseDto>>
        GetCarFeedbacksAsync(int carId);

    /// <summary>
    /// Deletes a feedback record.
    /// </summary>
    /// <param name="id">
    /// Unique identifier of the feedback.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation.
    /// </returns>
    Task DeleteFeedbackAsync(int id);
}