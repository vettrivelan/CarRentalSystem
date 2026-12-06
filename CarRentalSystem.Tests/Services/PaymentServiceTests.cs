using AutoMapper;
using CarRentalSystem.API.Services;
using CarRentalSystem.Core.Common.Exceptions;
using CarRentalSystem.Core.Entities;
using CarRentalSystem.Core.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;

namespace CarRentalSystem.Tests.Services;

/// <summary>
/// Unit tests for PaymentService business logic.
/// Verifies payment creation, retrieval,
/// validation, and deletion operations.
/// </summary>

public class PaymentServiceTests
{

    private readonly Mock<IPaymentRepository> _paymentRepositoryMock;
    private readonly Mock<IRepositoryWrapper> _repositoryWrapperMock;
    private readonly Mock<IBookingRepository> _bookingRepositoryMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly Mock<ILogger<PaymentService>> _loggerMock;
    private readonly PaymentService _paymentService;

    /// <summary>
    /// Initializes mocks and PaymentService instance for testing.
    /// </summary>

    public PaymentServiceTests()
    {
        _paymentRepositoryMock = new Mock<IPaymentRepository>();
        _bookingRepositoryMock = new Mock<IBookingRepository>();
        _repositoryWrapperMock =
            new Mock<IRepositoryWrapper>();
        _mapperMock = new Mock<IMapper>();
        _loggerMock = new Mock<ILogger<PaymentService>>();
        _repositoryWrapperMock
        .Setup(x => x.Payments)
        .Returns(_paymentRepositoryMock.Object);

        _repositoryWrapperMock
            .Setup(x => x.Bookings)
            .Returns(_bookingRepositoryMock.Object);



        _paymentService = new PaymentService(
            _repositoryWrapperMock.Object,
            _loggerMock.Object,
            _mapperMock.Object);

    }

    /// <summary>
    /// Verifies that CreatePaymentAsync creates a payment
    /// successfully when the booking exists and no payment
    /// has been created previously.
    /// </summary>

    [Fact]
    public async Task CreatePaymentAsync_ShouldCreatePayment_WhenBookingExists()
    {
        // Arrange
        var dto = new CreatePaymentDto
        {
            BookingId = 1,
            Amount = 5000,
            PaymentMethod = "UPI"
        };

        var booking = new Booking
        {
            Id = 1,
            TotalCost = 0
        };

        var paymentResponse = new PaymentResponseDto
        {
            BookingId = 1,
            Amount = 5000
        };

        _paymentRepositoryMock
            .Setup(x => x.GetByBookingIdAsync(1))
            .ReturnsAsync((Payment?)null);

        _bookingRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(booking);

        _mapperMock
            .Setup(x => x.Map<PaymentResponseDto>(It.IsAny<Payment>()))
            .Returns(paymentResponse);

        // Act
        var result = await _paymentService.CreatePaymentAsync(dto);

        // Assert
        Assert.NotNull(result);

        _paymentRepositoryMock.Verify(
            x => x.AddAsync(It.IsAny<Payment>()),
            Times.Once);

        _bookingRepositoryMock.Verify(
            x => x.UpdateAsync(It.IsAny<Booking>()),
            Times.Once);
    }

    /// <summary>
    /// Verifies that CreatePaymentAsync throws ConflictException
    /// when a payment already exists for the booking.
    /// </summary>

    [Fact]
    public async Task CreatePaymentAsync_ShouldThrowConflictException_WhenPaymentAlreadyExists()
    {
        // Arrange
        var dto = new CreatePaymentDto
        {
            BookingId = 1,
            Amount = 5000,
            PaymentMethod = "UPI"
        };

        _paymentRepositoryMock
            .Setup(x => x.GetByBookingIdAsync(1))
            .ReturnsAsync(new Payment());

        // Act & Assert
        await Assert.ThrowsAsync<ConflictException>(
            () => _paymentService.CreatePaymentAsync(dto));
    }

    /// <summary>
    /// Verifies that CreatePaymentAsync throws NotFoundException
    /// when the specified booking does not exist.
    /// </summary>

    [Fact]
    public async Task CreatePaymentAsync_ShouldThrowNotFoundException_WhenBookingNotFound()
    {
        var dto = new CreatePaymentDto
        {
            BookingId = 1,
            Amount = 5000,
            PaymentMethod = "UPI"
        };

        _paymentRepositoryMock
            .Setup(x => x.GetByBookingIdAsync(1))
            .ReturnsAsync((Payment?)null);

        _bookingRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync((Booking?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _paymentService.CreatePaymentAsync(dto));
    }

    /// <summary>
    /// Verifies that GetAllPaymentsAsync returns
    /// all available payment records.
    /// </summary>

    [Fact]
    public async Task GetAllPaymentsAsync_ShouldReturnPayments()
    {
        var payments = new List<Payment>
    {
        new Payment(),
        new Payment()
    };

        var response = new List<PaymentResponseDto>
    {
        new(),
        new()
    };

        _paymentRepositoryMock
            .Setup(x => x.GetAllAsync())
            .ReturnsAsync(payments);

        _mapperMock
            .Setup(x => x.Map<IEnumerable<PaymentResponseDto>>(payments))
            .Returns(response);

        var result = await _paymentService.GetAllPaymentsAsync();

        Assert.Equal(2, result.Count());
    }

    /// <summary>
    /// Verifies that GetPaymentByIdAsync returns payment details
    /// when the specified payment exists.
    /// </summary>

    [Fact]
    public async Task GetPaymentByIdAsync_ShouldReturnPayment_WhenExists()
    {
        var payment = new Payment { Id = 1 };

        var dto = new PaymentResponseDto();

        _paymentRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(payment);

        _mapperMock
            .Setup(x => x.Map<PaymentResponseDto>(payment))
            .Returns(dto);

        var result = await _paymentService.GetPaymentByIdAsync(1);

        Assert.NotNull(result);
    }

    /// <summary>
    /// Verifies that GetPaymentByIdAsync returns null
    /// when the specified payment does not exist.
    /// </summary>

    [Fact]
    public async Task GetPaymentByIdAsync_ShouldReturnNull_WhenNotFound()
    {
        _paymentRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync((Payment?)null);

        var result = await _paymentService.GetPaymentByIdAsync(1);

        Assert.Null(result);
    }

    /// <summary>
    /// Verifies that GetPaymentByBookingIdAsync returns payment details
    /// when a payment exists for the specified booking.
    /// </summary>

    [Fact]
    public async Task GetPaymentByBookingIdAsync_ShouldReturnPayment()
    {
        var payment = new Payment();

        _paymentRepositoryMock
            .Setup(x => x.GetByBookingIdAsync(1))
            .ReturnsAsync(payment);

        _mapperMock
            .Setup(x => x.Map<PaymentResponseDto>(payment))
            .Returns(new PaymentResponseDto());

        var result =
            await _paymentService.GetPaymentByBookingIdAsync(1);

        Assert.NotNull(result);
    }

    /// <summary>
    /// Verifies that GetPaymentByBookingIdAsync returns null
    /// when no payment exists for the specified booking.
    /// </summary>

    [Fact]
    public async Task GetPaymentByBookingIdAsync_ShouldReturnNull_WhenNotFound()
    {
        _paymentRepositoryMock
            .Setup(x => x.GetByBookingIdAsync(1))
            .ReturnsAsync((Payment?)null);

        var result =
            await _paymentService.GetPaymentByBookingIdAsync(1);

        Assert.Null(result);
    }

    /// <summary>
    /// Verifies that DeletePaymentAsync deletes the payment
    /// when the specified payment exists.
    /// </summary>

    [Fact]
    public async Task DeletePaymentAsync_ShouldDeletePayment_WhenExists()
    {
        _paymentRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(new Payment());

        var result =
            await _paymentService.DeletePaymentAsync(1);

        Assert.True(result);

        _paymentRepositoryMock.Verify(
            x => x.DeleteAsync(1),
            Times.Once);
    }

    /// <summary>
    /// Verifies that DeletePaymentAsync returns false
    /// when the specified payment does not exist.
    /// </summary>

    [Fact]
    public async Task DeletePaymentAsync_ShouldReturnFalse_WhenPaymentNotFound()
    {
        _paymentRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync((Payment?)null);

        var result =
            await _paymentService.DeletePaymentAsync(1);

        Assert.False(result);
    }
}