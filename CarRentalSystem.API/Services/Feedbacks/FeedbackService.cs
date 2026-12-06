using CarRentalSystem.Core.Constants;
using CarRentalSystem.Core.DTOs;
using CarRentalSystem.Core.Entities;
using CarRentalSystem.Core.Common.Exceptions;
using CarRentalSystem.Core.Interfaces;
using AutoMapper;

namespace CarRentalSystem.API.Services.Feedbacks;

/// <summary>
/// Provides business logic for feedback operations.
/// </summary>
public class FeedbackService : IFeedbackService
{
    private readonly IRepositoryWrapper _repository;
    private readonly ILogger<FeedbackService> _logger;
    private readonly IMapper _mapper;

    /// <summary>
    /// Initializes a new instance of the FeedbackService class.
    /// </summary>
    /// <param name="feedbackRepository">
    /// Repository for feedback data operations.
    /// </param>
    /// <param name="bookingRepository">
    /// Repository for booking data operations.
    /// </param>
    /// <param name="userRepository">
    /// Repository for user data operations.
    /// </param>
    /// <param name="logger">
    /// Logger instance for feedback service.
    /// </param>
    public FeedbackService(
    IRepositoryWrapper repository,
    IMapper mapper,
    ILogger<FeedbackService> logger)
    {
        _repository = repository;
        _logger = logger;
        _mapper = mapper;
    }

    /// <summary>
    /// Creates feedback for a completed booking.
    /// </summary>
    /// <param name="dto">
    /// Feedback details including booking identifier, rating, and comment.
    /// </param>
    /// <returns>
    /// Returns the created feedback.
    /// </returns>
    public async Task<FeedbackResponseDto> CreateFeedbackAsync(
        CreateFeedbackDto dto)
    {
        if (dto.Rating < 1 || dto.Rating > 5)
        {
            _logger.LogWarning(
                "Invalid feedback rating {Rating}",
                dto.Rating);

            throw new BadRequestException(
                FeedbackMessages.InvalidRating);
        }

        Booking? booking =
            await _repository.Bookings.GetByIdAsync(dto.BookingId);

        if (booking == null)
        {
            _logger.LogWarning(
                "Booking not found. BookingId {BookingId}",
                dto.BookingId);

            throw new NotFoundException(
                FeedbackMessages.BookingNotFound);
        }

        if (booking.BookingStatus !=
            BookingStatusConstants.Completed)
        {
            _logger.LogWarning(
                "Feedback attempted before booking completion. BookingId {BookingId}",
                dto.BookingId);
            throw new BadRequestException(
                FeedbackMessages.FeedbackAllowedOnlyAfterCompletion);
        }

        Feedback feedback =
            new Feedback
        {
        BookingId = booking.Id,
        UserId = booking.UserId,
        CarId = booking.CarId,
        Rating = dto.Rating,
        Comment = dto.Comment
        };

        await _repository.Feedbacks.AddAsync(feedback);

        _logger.LogInformation(
            "Feedback created successfully for BookingId {BookingId}",
            dto.BookingId);

        User? user =
            await _repository.Users.GetByIdAsync(booking.UserId);

        return new FeedbackResponseDto
        {
            Id = feedback.Id,
            CarId = feedback.CarId,
            UserName =
                user == null
                ? string.Empty
                : $"{user.FirstName} {user.LastName}".Trim(),
            Rating = feedback.Rating,
            Comment = feedback.Comment
        };
    }

    /// <summary>
    /// Retrieves all feedback records.
    /// </summary>
    /// <returns>
    /// Returns all feedback records in the system.
    /// </returns>

    public async Task<IEnumerable<FeedbackResponseDto>>
        GetAllFeedbacksAsync()
    {
        _logger.LogInformation(
            "Retrieving all feedback records");

        IEnumerable<Feedback> feedbacks =
            await _repository.Feedbacks.GetAllAsync();

        return _mapper.Map<IEnumerable<FeedbackResponseDto>>(
            feedbacks);
    }

    /// <summary>
    /// Retrieves feedback records for a specific car.
    /// </summary>
    /// <param name="carId">
    /// Unique identifier of the car.
    /// </param>
    /// <returns>
    /// Returns all feedback associated with the specified car.
    /// </returns>
    public async Task<IEnumerable<FeedbackResponseDto>>
        GetCarFeedbacksAsync(int carId)
    {
        _logger.LogInformation(
            "Retrieving feedback for CarId {CarId}",
            carId);

        IEnumerable<Feedback> feedbacks =
            await _repository.Feedbacks.GetByCarIdAsync(carId);

        return _mapper.Map<IEnumerable<FeedbackResponseDto>>(
            feedbacks);
    }

    /// <summary>
    /// Deletes a feedback record.
    /// </summary>
    /// <param name="id">
    /// Unique identifier of the feedback.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation.
    /// </returns>

    public async Task DeleteFeedbackAsync(int id)
    {
        Feedback? feedback =
            await _repository.Feedbacks.GetByIdAsync(id);

        if (feedback == null)
        {
            _logger.LogWarning(
                "Feedback not found. FeedbackId {FeedbackId}",
                id);

            throw new NotFoundException(
                FeedbackMessages.FeedbackNotFound);
        }

        await _repository.Feedbacks.DeleteAsync(id);

        _logger.LogInformation(
            "Feedback deleted successfully. Id {FeedbackId}",
            id);
    }
}