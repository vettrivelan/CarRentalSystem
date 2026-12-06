using CarRentalSystem.API.Services.Bookings;
using CarRentalSystem.Core.Common.Constants;
using CarRentalSystem.Core.Constants;
using CarRentalSystem.Core.DTOs;
using CarRentalSystem.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;


namespace CarRentalSystem.API.Controllers;

/// <summary>
/// Handles booking related operations.
/// </summary>

[ApiController]
[Route("api/bookings")]
[Authorize]
public class BookingController : ControllerBase
{
    private readonly IBookingService _bookingService;
    private readonly ILogger<BookingController> _logger;

    /// <summary>
    /// Initializes a new instance of BookingController.
    /// </summary>
    /// <param name="bookingService">Booking service.</param>
    /// <param name="logger">Logger instance.</param>
    public BookingController(
        IBookingService bookingService,
        ILogger<BookingController> logger)
    {
        _bookingService = bookingService;
        _logger = logger;                           
    }

    /// <summary>
    /// Get all bookings
    /// </summary>
    /// <returns>Returns all bookings</returns>
    [HttpGet]
    [Authorize(Roles = Roles.Admin)]

    [ProducesResponseType(
    typeof(IEnumerable<BookingSummaryDto>),
    StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetAllBookings()
    {
        _logger.LogInformation(
            "Fetching all bookings");
        IEnumerable<BookingSummaryDto> bookings =
            await _bookingService.GetAllBookingsAsync();
        _logger.LogInformation(
            "Retrieved all bookings");
        return Ok(bookings);
    }

    /// <summary>
    /// Get booking by Id
    /// </summary>
    /// <param name="id">Booking Id</param>
    /// <returns>Booking details</returns>
    [Authorize(Roles = Roles.Admin)]
    [HttpGet("{id}")]

    [ProducesResponseType(typeof(BookingDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetBookingById(int id)
    {
        BookingDetailDto booking =
            await _bookingService.GetBookingByIdAsync(id);

        _logger.LogInformation(
            "Retrieved BookingId={BookingId}",
            id);

        return Ok(booking);
    }

    /// <summary>
    /// Get current user's bookings
    /// </summary>
    /// <returns>User booking list</returns>
    [HttpGet("my-bookings")]
    [Authorize(Roles = Roles.Customer)]

    [ProducesResponseType(typeof(IEnumerable<MyBookingDto>),StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetMyBookings()
    {
        string? userIdClaim =
            User.FindFirstValue(
                ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdClaim, out int userId))
        {
            return Unauthorized(
                new ErrorResponseDto
                {
                    StatusCode = StatusCodes.Status401Unauthorized,
                    Message = BookingMessages.UserNotAuthenticated
                });
        }

        _logger.LogInformation(
            "Fetching bookings for UserId={UserId}",
            userId);

        IEnumerable<MyBookingDto> bookings =
            await _bookingService.GetMyBookingsAsync(userId);

        return Ok(bookings);
    }

    /// <summary>
    /// Create a new booking
    /// </summary>
    /// <param name="bookingDto">Booking details</param>
    /// <returns>Created booking</returns>
    [HttpPost]
    [Authorize(Roles = Roles.Customer)]

    [ProducesResponseType(typeof(BookingResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> AddBooking(
    BookingDto bookingDto)
    {
        string? userIdClaim =
    User.FindFirstValue(
        ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdClaim, out int userId))
        {
            return Unauthorized(
                new ErrorResponseDto
                {
                    StatusCode = StatusCodes.Status401Unauthorized,
                    Message = BookingMessages.UserNotAuthenticated
                });
        }
        

        BookingResponseDto booking =
            await _bookingService.AddBookingAsync(
                bookingDto,
                userId);

        return StatusCode(
            StatusCodes.Status201Created,
            booking);
    }

    /// <summary>
    /// Update an existing booking
    /// </summary>
    /// <param name="id">Booking Id</param>
    /// <param name="bookingDto">Updated booking details</param>
    /// <returns>Update result</returns>
    [HttpPut("{id}")]
    [Authorize(Roles = Roles.Customer)]

    [ProducesResponseType(
    typeof(SuccessResponseDto),
    StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UpdateBooking(
    int id,
    BookingUpdateDto bookingDto)
    {
        _logger.LogInformation(
            "Updating BookingId={BookingId}",
            id);

        await _bookingService.UpdateBookingAsync(
            id,
            bookingDto);

        _logger.LogInformation(
            "Booking updated successfully. BookingId={BookingId}",
            id);

        return Ok(
            new SuccessResponseDto
    {
        Message =
            BookingMessages.BookingUpdatedSuccessfully
    });
    }

    /// <summary>
    /// Delete a booking
    /// </summary>
    /// <param name="id">Booking Id</param>
    /// <returns>No content if deleted successfully</returns>
    [HttpDelete("{id}")]
    [Authorize(Roles = Roles.Admin)]

    [ProducesResponseType(
    typeof(SuccessResponseDto),
    StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> DeleteBooking(int id)
    {
        _logger.LogInformation(
            "Deleting BookingId={BookingId}",
            id);
        await _bookingService.DeleteBookingAsync(id);
        _logger.LogInformation(
            "Booking deleted successfully. BookingId={BookingId}",
            id);
        return Ok(new SuccessResponseDto
        {
            Message = BookingMessages.BookingDeletedSuccessfully
        });
    }

    /// <summary>
    /// Approve a booking
    /// </summary>
    /// <param name="id">Booking Id</param>
    /// <returns>Approval result</returns>
    [HttpPut("{id}/approve")]
    [Authorize(Roles = Roles.Admin)]

    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ApproveBooking(int id)
    {
        _logger.LogInformation(
            "Approving BookingId={BookingId}",
            id);
        await _bookingService.ApproveBookingAsync(id);
        _logger.LogInformation(
            "Booking approved. BookingId={BookingId}",
            id);

        return Ok(
            new SuccessResponseDto
    {
        Message =
            BookingMessages.BookingApprovedSuccessfully
    });
    }

    /// <summary>
    /// Reject a booking
    /// </summary>
    /// <param name="id">Booking Id</param>
    /// <returns>Rejection result</returns>
    [HttpPut("{id}/reject")]
    [Authorize(Roles = Roles.Admin)]

    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> RejectBooking(int id)
    {
        _logger.LogInformation(
            "Rejecting BookingId={BookingId}",
            id);
        await _bookingService.RejectBookingAsync(id);
        _logger.LogInformation(
            "Booking rejected. BookingId={BookingId}",
            id);
        return Ok(
            new SuccessResponseDto
    {
        Message =
            BookingMessages.BookingRejectedSuccessfully
    });
    }

    /// <summary>
    /// Start rental for a booking
    /// </summary>
    /// <param name="id">Booking Id</param>
    /// <returns>Rental start result</returns>
    [HttpPut("{id}/start-rental")]
    [Authorize(Roles = Roles.Admin)]

    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> StartRental(int id)
    {
        _logger.LogInformation(
            "Starting rental for BookingId={BookingId}",
            id);
        await _bookingService.StartRentalAsync(id);
        _logger.LogInformation(
            "Rental started. BookingId={BookingId}",
            id);

        return Ok(
            new SuccessResponseDto
    {
        Message =
            BookingMessages.RentalStartedSuccessfully
    });
    }

    /// <summary>
    /// Return rented car
    /// </summary>
    /// <param name="id">Booking Id</param>
    /// <returns>Car return result</returns>
    [HttpPut("{id}/return-car")]
    [Authorize(Roles = Roles.Admin)]

    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ReturnCar(int id)
    {
        _logger.LogInformation(
            "Returning car for BookingId={BookingId}",
            id);
        await _bookingService.ReturnCarAsync(id);

        _logger.LogInformation(
            "Car returned. BookingId={BookingId}",
            id);

        return Ok(
            new SuccessResponseDto
    {
        Message =
            BookingMessages.CarReturnedSuccessfully
    });
    }

    /// <summary>
    /// Calculate booking cost
    /// </summary>
    /// <param name="dto">Cost calculation details</param>
    /// <returns>Calculated booking cost</returns>
    [HttpPost("calculate-cost")]
    [Authorize(Roles = Roles.Customer)]

    [ProducesResponseType(typeof(CalculateCostResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> CalculateCost(
    CalculateCostDto dto)
    {
        _logger.LogInformation(
            "Calculating booking cost");

        CalculateCostResponseDto result =
            await _bookingService.CalculateCostAsync(dto);

        _logger.LogInformation(
            "Booking cost calculated successfully");

        return Ok(result);
    }
}
