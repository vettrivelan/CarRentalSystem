using CarRentalSystem.Core.Common.Exceptions;
using CarRentalSystem.Core.Constants;
using CarRentalSystem.Core.DTOs;
using CarRentalSystem.Core.Entities;
using CarRentalSystem.Core.Interfaces;
using AutoMapper;

namespace CarRentalSystem.API.Services;

/// <summary>
/// Handles payment business operations.
/// </summary>
public class PaymentService : IPaymentService
{
    private readonly IRepositoryWrapper _repository;
    private readonly ILogger<PaymentService> _logger;
    private readonly IMapper _mapper;


    /// <summary>
    /// Initializes a new instance of PaymentService.
    /// </summary>
    /// <param name="paymentRepository">Payment repository.</param>
    /// <param name="bookingRepository">Booking repository.</param>
    /// <param name="logger">Logger instance.</param>
    /// <param name="mapper">AutoMapper instance.</param>
    public PaymentService(
    IRepositoryWrapper repository,
    ILogger<PaymentService> logger,
    IMapper mapper)
    {
        _repository = repository;
        _logger = logger;
        _mapper = mapper;
    }

    /// <summary>
    /// Creates a payment for a booking.
    /// </summary>
    /// <param name="dto">Payment creation request.</param>
    /// <returns>Created payment details.</returns>
    public async Task<PaymentResponseDto>
    CreatePaymentAsync(CreatePaymentDto dto)
    {
        _logger.LogInformation(
            "Creating payment for BookingId={BookingId}",
            dto.BookingId);

        Payment? existingPayment =
            await _repository.Payments
                .GetByBookingIdAsync(dto.BookingId);

        if (existingPayment != null)
        {
            _logger.LogWarning(
                "Payment already exists for BookingId={BookingId}",
                dto.BookingId);

            throw new ConflictException(
                PaymentMessages.PaymentAlreadyExists);
        }

        Booking? booking =
            await _repository.Bookings
                .GetByIdAsync(dto.BookingId);

        if (booking == null)
        {
            _logger.LogWarning(
                "Booking not found. BookingId={BookingId}",
                dto.BookingId);

            throw new NotFoundException(
                BookingMessages.BookingNotFound);
        }

        Payment payment = new Payment
        {
            BookingId = dto.BookingId,
            Amount = dto.Amount,
            PaymentMethod = dto.PaymentMethod,
            PaymentStatus = PaymentStatusConstants.Success,
            TransactionId = Guid.NewGuid().ToString(),
            InvoiceNumber =
                $"{InvoiceConstants.Prefix}-{DateTime.UtcNow.Ticks}",
            RefundAmount = 0
        };

        await _repository.Payments.AddAsync(payment);

        booking.TotalCost = dto.Amount;
        

        await _repository.Bookings.UpdateAsync(
            booking);

        _logger.LogInformation(
            "Payment created successfully. PaymentId={PaymentId}",
            payment.Id);

        return _mapper.Map<PaymentResponseDto>(
            payment);
    }

    /// <summary>
    /// Retrieves all payments.
    /// </summary>
    /// <returns>Collection of payments.</returns>
    public async Task<IEnumerable<PaymentResponseDto>>
    GetAllPaymentsAsync()
    {
        _logger.LogInformation(
            "Fetching all payments");

        IEnumerable<Payment> payments =
            await _repository.Payments.GetAllAsync();

        IEnumerable<PaymentResponseDto> result =
            _mapper.Map<IEnumerable<PaymentResponseDto>>(
                payments);

        _logger.LogInformation(
            "Retrieved all payments successfully");

        return result;
    }


    /// <summary>
    /// Retrieves payment by identifier.
    /// </summary>
    /// <param name="id">Payment identifier.</param>
    /// <returns>Payment details if found.</returns>
    public async Task<PaymentResponseDto?>
    GetPaymentByIdAsync(int id)
    {
        _logger.LogInformation(
            "Fetching payment. PaymentId={PaymentId}",
            id);

        Payment? payment =
            await _repository.Payments.GetByIdAsync(id);

        if (payment == null)
        {
            _logger.LogWarning(
                "Payment not found. PaymentId={PaymentId}",
                id);

            return null;
        }

        _logger.LogInformation(
            "Retrieved payment. PaymentId={PaymentId}",
            id);

        return _mapper.Map<PaymentResponseDto>(
            payment);
    }

    /// <summary>
    /// Retrieves payment by booking identifier.
    /// </summary>
    /// <param name="bookingId">Booking identifier.</param>
    /// <returns>Payment details if found.</returns>
    public async Task<PaymentResponseDto?> GetPaymentByBookingIdAsync(
        int bookingId)
    {
        _logger.LogInformation(
            "Fetching payment for BookingId={BookingId}",
            bookingId);

        Payment? payment =
            await _repository.Payments.GetByBookingIdAsync(
                bookingId);

        if (payment == null)
        {
            _logger.LogWarning(
                "Payment not found for BookingId={BookingId}",
                bookingId);

            return null;
        }

        return _mapper.Map<PaymentResponseDto>(
            payment);
    }

    /// <summary>
    /// Retrieves payments for a specific user.
    /// </summary>
    /// <param name="userId">User identifier.</param>
    /// <returns>User payment history.</returns>
    public async Task<IEnumerable<PaymentResponseDto>>
    GetMyPaymentsAsync(int userId)
    {
        _logger.LogInformation(
            "Fetching payments for UserId={UserId}",
            userId);

        IEnumerable<Payment> payments =
            await _repository.Payments
                .GetPaymentsByUserIdAsync(userId);

        return _mapper.Map<
            IEnumerable<PaymentResponseDto>>(
                payments);
    }

    /// <summary>
    /// Deletes a payment.
    /// </summary>
    /// <param name="id">Payment identifier.</param>
    /// <returns>True if deleted successfully.</returns>
    public async Task<bool> DeletePaymentAsync(int id)
    {
        Payment? payment =
            await _repository.Payments.GetByIdAsync(id);

        if (payment == null)
        {
            return false;
        }

        await _repository.Payments.DeleteAsync(id);

        _logger.LogInformation(
            "Payment deleted. PaymentId={PaymentId}",
            id);

        return true;
    }
}