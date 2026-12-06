using CarRentalSystem.API.Services.Bookings;
using CarRentalSystem.Core.Common.Exceptions;
using CarRentalSystem.Core.Constants;
using CarRentalSystem.Core.DTOs;
using CarRentalSystem.Core.Entities;
using CarRentalSystem.Core.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace CarRentalSystem.Tests.Services;

/// <summary>
/// Unit tests for BookingService business logic.
/// Verifies booking creation, validation, approval,
/// deletion, rental lifecycle, and cost calculation.
/// </summary>
public class BookingServiceTests
{
    private readonly Mock<IBookingRepository> _bookingRepositoryMock;
    private readonly Mock<ICarRepository> _carRepositoryMock;
    private readonly Mock<IRepositoryWrapper> _repositoryWrapperMock;
    private readonly Mock<ILogger<BookingService>> _loggerMock;
    private readonly BookingService _bookingService;

    /// <summary>
    /// Initializes mocks and BookingService instance for testing.
    /// </summary>

    public BookingServiceTests()
    {
        _bookingRepositoryMock =
            new Mock<IBookingRepository>();

        _carRepositoryMock =
            new Mock<ICarRepository>();

        _repositoryWrapperMock =
            new Mock<IRepositoryWrapper>();

        _loggerMock =
            new Mock<ILogger<BookingService>>();

        _repositoryWrapperMock
            .Setup(x => x.Bookings)
            .Returns(_bookingRepositoryMock.Object);

        _repositoryWrapperMock
            .Setup(x => x.Cars)
            .Returns(_carRepositoryMock.Object);

        _bookingService =
            new BookingService(
                _repositoryWrapperMock.Object,
                _loggerMock.Object);
    }

    /// <summary>
    /// Verifies that AddBookingAsync throws NotFoundException
    /// when the selected car does not exist.
    /// </summary>

    [Fact]
    public async Task AddBookingAsync_ShouldThrowNotFound_WhenCarNotExists()
    {
        BookingDto dto = new BookingDto
        {
            CarId = 1,
            StartDate = DateTime.UtcNow,
            EndDate = DateTime.UtcNow.AddDays(2)
        };

        _carRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync((Car?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _bookingService.AddBookingAsync(dto, 1));
    }

    /// <summary>
    /// Verifies that AddBookingAsync throws BadRequestException
    /// when the booking dates are invalid.
    /// </summary>

    [Fact]
    public async Task AddBookingAsync_ShouldThrowBadRequest_WhenDatesInvalid()
    {
        BookingDto dto = new BookingDto
        {
            CarId = 1,
            StartDate = DateTime.UtcNow,
            EndDate = DateTime.UtcNow
        };

        Car car = new Car
        {
            Id = 1,
            RentalPricePerDay = 100
        };

        _carRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(car);

        await Assert.ThrowsAsync<BadRequestException>(
            () => _bookingService.AddBookingAsync(dto, 1));
    }

    /// <summary>
    /// Verifies that AddBookingAsync throws ConflictException
    /// when an overlapping booking already exists.
    /// </summary>

    [Fact]
    public async Task AddBookingAsync_ShouldThrowConflict_WhenOverlapExists()
    {
        BookingDto dto = new BookingDto
        {
            CarId = 1,
            StartDate = DateTime.UtcNow,
            EndDate = DateTime.UtcNow.AddDays(3)
        };

        Car car = new Car
        {
            Id = 1,
            RentalPricePerDay = 100
        };

        _carRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(car);

        _bookingRepositoryMock
            .Setup(x => x.HasOverlappingBookingAsync(
                It.IsAny<int>(),
                It.IsAny<DateTime>(),
                It.IsAny<DateTime>()))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<ConflictException>(
            () => _bookingService.AddBookingAsync(dto, 1));
    }

    /// <summary>
    /// Verifies that AddBookingAsync creates a booking successfully
    /// and calculates the correct rental cost.
    /// </summary>

    [Fact]
    public async Task AddBookingAsync_ShouldCreateBookingSuccessfully()
    {
        BookingDto dto = new BookingDto
        {
            CarId = 1,
            StartDate = DateTime.UtcNow,
            EndDate = DateTime.UtcNow.AddDays(5)
        };

        Car car = new Car
        {
            Id = 1,
            RentalPricePerDay = 100
        };

        _carRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(car);

        _bookingRepositoryMock
            .Setup(x => x.HasOverlappingBookingAsync(
                It.IsAny<int>(),
                It.IsAny<DateTime>(),
                It.IsAny<DateTime>()))
            .ReturnsAsync(false);

        BookingResponseDto result =
            await _bookingService.AddBookingAsync(dto, 10);

        Assert.NotNull(result);
        Assert.Equal(500, result.TotalCost);

        _bookingRepositoryMock.Verify(
            x => x.AddAsync(It.IsAny<Booking>()),
            Times.Once);
    }

    /// <summary>
    /// Verifies that ApproveBookingAsync throws ConflictException
    /// when the booking status is not Pending.
    /// </summary>

    [Fact]
    public async Task ApproveBookingAsync_ShouldThrowConflict_WhenNotPending()
    {
        Booking booking = new Booking
        {
            Id = 1,
            BookingStatus =
                BookingStatusConstants.Approved
        };

        _bookingRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(booking);

        await Assert.ThrowsAsync<ConflictException>(
            () => _bookingService.ApproveBookingAsync(1));
    }

    /// <summary>
    /// Verifies that DeleteBookingAsync deletes the booking
    /// when the booking status is Pending.
    /// </summary>

    [Fact]
    public async Task DeleteBookingAsync_ShouldDelete_WhenPending()
    {
        Booking booking = new Booking
        {
            Id = 1,
            BookingStatus =
                BookingStatusConstants.Pending
        };

        _bookingRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(booking);

        await _bookingService.DeleteBookingAsync(1);

        _bookingRepositoryMock.Verify(
            x => x.DeleteAsync(1),
            Times.Once);
    }

    /// <summary>
    /// Verifies that DeleteBookingAsync throws ConflictException
    /// when the booking status is not Pending.
    /// </summary>

    [Fact]
    public async Task DeleteBookingAsync_ShouldThrowConflict_WhenNotPending()
    {
        Booking booking = new Booking
        {
            Id = 1,
            BookingStatus =
                BookingStatusConstants.Approved
        };

        _bookingRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(booking);

        await Assert.ThrowsAsync<ConflictException>(
            () => _bookingService.DeleteBookingAsync(1));
    }

    /// <summary>
    /// Verifies that CalculateCostAsync returns the correct
    /// rental duration and total rental cost.
    /// </summary>

    [Fact]
    public async Task CalculateCostAsync_ShouldReturnCorrectCost()
    {
        CalculateCostDto dto =
            new CalculateCostDto
            {
                CarId = 1,
                StartDate = DateTime.UtcNow,
                EndDate = DateTime.UtcNow.AddDays(4)
            };

        Car car = new Car
        {
            Id = 1,
            RentalPricePerDay = 100
        };

        _carRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(car);

        CalculateCostResponseDto result =
            await _bookingService.CalculateCostAsync(dto);

        Assert.Equal(4, result.TotalDays);
        Assert.Equal(400, result.TotalCost);
    }

    /// <summary>
    /// Verifies that CalculateCostAsync throws NotFoundException
    /// when the selected car does not exist.
    /// </summary>

    [Fact]
    public async Task CalculateCostAsync_ShouldThrowNotFound_WhenCarMissing()
    {
        CalculateCostDto dto =
            new CalculateCostDto
            {
                CarId = 999,
                StartDate = DateTime.UtcNow,
                EndDate = DateTime.UtcNow.AddDays(2)
            };

        _carRepositoryMock
            .Setup(x => x.GetByIdAsync(999))
            .ReturnsAsync((Car?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _bookingService.CalculateCostAsync(dto));
    }

    /// <summary>
    /// Verifies that StartRentalAsync throws ConflictException
    /// when the booking is not in Approved status.
    /// </summary>

    [Fact]
    public async Task StartRentalAsync_ShouldThrowConflict_WhenNotApproved()
    {
        Booking booking = new Booking
        {
            Id = 1,
            BookingStatus =
                BookingStatusConstants.Pending
        };

        _bookingRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(booking);

        await Assert.ThrowsAsync<ConflictException>(
            () => _bookingService.StartRentalAsync(1));
    }

    /// <summary>
    /// Verifies that ReturnCarAsync throws ConflictException
    /// when the booking is not in Active status.
    /// </summary>

    [Fact]
    public async Task ReturnCarAsync_ShouldThrowConflict_WhenNotActive()
    {
        Booking booking = new Booking
        {
            Id = 1,
            BookingStatus =
                BookingStatusConstants.Approved
        };

        _bookingRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(booking);

        await Assert.ThrowsAsync<ConflictException>(
            () => _bookingService.ReturnCarAsync(1));
    }
}