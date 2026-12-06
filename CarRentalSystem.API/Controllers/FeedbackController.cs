using CarRentalSystem.Core.Common.Constants;
using CarRentalSystem.Core.Constants;
using CarRentalSystem.Core.DTOs;
using CarRentalSystem.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarRentalSystem.API.Controllers;

/// <summary>
/// Manages customer feedback operations.
/// </summary>
[Route("api/[controller]")]
[ApiController]
[Authorize]
public class FeedbackController : ControllerBase
{
    private readonly IFeedbackService _feedbackService;
    private readonly ILogger<FeedbackController> _logger;

    /// <summary>
    /// Initializes a new instance of the FeedbackController class.
    /// </summary>
    /// <param name="feedbackService">Feedback service.</param>
    /// <param name="logger">Logger instance.</param>
    public FeedbackController(
        IFeedbackService feedbackService,
        ILogger<FeedbackController> logger)
    {
        _feedbackService = feedbackService;
        _logger = logger;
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
    [Authorize(Roles = Roles.Customer)]
    [HttpPost]
    [ProducesResponseType(typeof(FeedbackResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateFeedback(
    [FromBody] CreateFeedbackDto dto)
    {
        _logger.LogInformation(
            "Creating feedback for BookingId {BookingId}",
            dto.BookingId);

        FeedbackResponseDto response =
            await _feedbackService.CreateFeedbackAsync(dto);

        _logger.LogInformation(
            "Feedback created successfully for BookingId {BookingId}",
            dto.BookingId);

        return StatusCode(
            StatusCodes.Status201Created,
            response);
    }

    /// <summary>
    /// Retrieves feedbacks for a specific car.
    /// </summary>
    /// <param name="carId">
    /// Unique identifier of the car.
    /// </param>
    /// <returns>
    /// Returns all feedback associated with the specified car.
    /// </returns>
    [AllowAnonymous]
    [HttpGet("car/{carId}")]
    [ProducesResponseType(typeof(IEnumerable<FeedbackResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetCarFeedbacks(
    int carId)
    {
        _logger.LogInformation(
            "Retrieving feedbacks for CarId {CarId}",
            carId);

        IEnumerable<FeedbackResponseDto> feedbacks =
            await _feedbackService.GetCarFeedbacksAsync(carId);

        _logger.LogInformation(
            "Retrieved feedbacks successfully for CarId {CarId}",
            carId);

        return Ok(feedbacks);
    }

    /// <summary>
    /// Retrieves all feedbacks.
    /// Admin only.
    /// </summary>
    /// <returns>
    /// Returns all feedback records in the system.
    /// </returns>
    [Authorize(Roles = Roles.Admin)]
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<FeedbackResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAllFeedbacks()
    {
        _logger.LogInformation(
            "Retrieving all feedbacks");

        IEnumerable<FeedbackResponseDto> feedbacks =
            await _feedbackService.GetAllFeedbacksAsync();

        _logger.LogInformation(
            "Retrieved all feedbacks successfully");

        return Ok(feedbacks);
    }

    /// <summary>
    /// Deletes feedback by id.
    /// Admin only.
    /// </summary>
    /// <param name="id">
    /// Unique identifier of the feedback.
    /// </param>
    /// <returns>
    /// Returns a success message when the feedback is deleted.
    /// </returns>
    [Authorize(Roles = Roles.Admin)]
    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(MessageResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteFeedback(
    int id)
    {
        _logger.LogInformation(
            "Deleting feedback. Id {FeedbackId}",
            id);

        await _feedbackService.DeleteFeedbackAsync(id);

        _logger.LogInformation(
            "Feedback deleted successfully. Id {FeedbackId}",
            id);

        return Ok(new MessageResponseDto
        {
            Message = FeedbackMessages.FeedbackDeletedSuccessfully
        });
    }
}