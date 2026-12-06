using CarRentalSystem.Core.Constants;
using CarRentalSystem.Core.DTOs;
using CarRentalSystem.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;


namespace CarRentalSystem.API.Controllers;

/// <summary>
/// Handles payment related operations.
/// </summary>
[Authorize]
[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
       
    private readonly IPaymentService _paymentService;
    private readonly ILogger<PaymentsController> _logger;

    /// <summary>
    /// Initializes a new instance of the PaymentsController.
    /// </summary>
    /// <param name="paymentService">Payment service dependency.</param>
    /// <param name="logger">Logger instance.</param>
    public PaymentsController(
    IPaymentService paymentService,
    ILogger<PaymentsController> logger)
    {
        _paymentService = paymentService;
        _logger = logger;
    }

    /// <summary>
    /// Retrieves all payments.
    /// Admin access only.
    /// </summary>
    /// <returns>List of payments</returns>
    [Authorize(Roles = "Admin")]
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<PaymentResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetAllPayments()
    {
        _logger.LogInformation(
            "Fetching all payments");

        IEnumerable<PaymentResponseDto> payments =
            await _paymentService.GetAllPaymentsAsync();

        _logger.LogInformation(
            "Retrieved all payments successfully");

        return Ok(payments);
    }

    /// <summary>
    /// Retrieves payment by id.
    /// </summary>
    /// <param name="id">Payment Id</param>
    [Authorize(Roles = "Admin")]
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(PaymentResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetPaymentById(int id)
    {
        _logger.LogInformation(
            "Fetching payment with Id={PaymentId}",
            id);

        PaymentResponseDto? payment =
            await _paymentService.GetPaymentByIdAsync(id);

        if (payment == null)
        {
            _logger.LogWarning(
                "Payment not found Id={PaymentId}",
                id);

            return NotFound(
                new ErrorResponseDto
                {
                    StatusCode = 404,
                    Message = PaymentMessages.PaymentNotFound
                });
        }

        _logger.LogInformation(
            "Payment retrieved successfully Id={PaymentId}",
            id);

        return Ok(payment);
    }

    /// <summary>
    /// Creates payment for a booking.
    /// </summary>
    [Authorize(Roles = "Customer")]
    [HttpPost]
    [ProducesResponseType(typeof(PaymentResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreatePayment(
    CreatePaymentDto dto)
    {
       
        PaymentResponseDto payment =
            await _paymentService.CreatePaymentAsync(dto);

        return CreatedAtAction(
            nameof(GetPaymentById),
            new { id = payment.PaymentId },
            payment);
    }

    /// <summary>
    /// Retrieves payment by booking id.
    /// </summary>
    /// <param name="bookingId">Booking Id</param>
    [Authorize(Roles = "Admin")]
    [HttpGet("booking/{bookingId}")]
    [ProducesResponseType(typeof(PaymentResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetPaymentByBookingId(
        int bookingId)
    {

        _logger.LogInformation(
            "Fetching payment for BookingId={BookingId}",
            bookingId);
        PaymentResponseDto? payment =
            await _paymentService
                .GetPaymentByBookingIdAsync(bookingId);

        if (payment == null)
        {
            return NotFound(
                new ErrorResponseDto
                {
                    StatusCode = 404,
                    Message = PaymentMessages.PaymentNotFound
                });
        }

        _logger.LogInformation(
            "Payment retrieved for BookingId={BookingId}",
            bookingId);

        return Ok(payment);
    }

    /// <summary>
    /// Retrieves current user's payments.
    /// </summary>
    /// <returns>User payment list</returns>
    [Authorize(Roles = "Customer")]
    [HttpGet("my-payments")]
    [ProducesResponseType(typeof(IEnumerable<PaymentResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetMyPayments()
    {
        string? userIdClaim =
            User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrWhiteSpace(userIdClaim))
        {
            return Unauthorized(
                new ErrorResponseDto
                {
                    StatusCode = StatusCodes.Status401Unauthorized,
                    Message = PaymentMessages.UserNotAuthenticated
                });
        }

        if (!int.TryParse(userIdClaim, out int userId))
        {
            return Unauthorized(
                new ErrorResponseDto
                {
                    StatusCode = StatusCodes.Status401Unauthorized,
                    Message = PaymentMessages.UserNotAuthenticated
                });
        }

        _logger.LogInformation(
            "Fetching payments for UserId={UserId}",
            userId);

        IEnumerable<PaymentResponseDto> payments =
            await _paymentService.GetMyPaymentsAsync(userId);

        _logger.LogInformation(
            "Retrieved payments for UserId={UserId}",
            userId);

        return Ok(payments);
    }

    /// <summary>
    /// Deletes a payment.
    /// Admin access only.
    /// </summary>
    /// <param name="id">Payment Id</param>
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(SuccessResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> DeletePayment(int id)
    {
        _logger.LogInformation(
            "Deleting payment Id={PaymentId}",
            id);

        bool deleted =
            await _paymentService.DeletePaymentAsync(id);

        if (!deleted)
        {
            _logger.LogWarning(
                "Delete failed. Payment not found Id={PaymentId}",
                id);

            return NotFound(
                new ErrorResponseDto
                {
                    StatusCode = StatusCodes.Status404NotFound,
                    Message = PaymentMessages.PaymentNotFound
                });
        }

        _logger.LogInformation(
            "Payment deleted successfully Id={PaymentId}",
            id);

        return Ok(
            new SuccessResponseDto
            {
                Message = PaymentMessages.PaymentDeletedSuccessfully
            });
    }

}