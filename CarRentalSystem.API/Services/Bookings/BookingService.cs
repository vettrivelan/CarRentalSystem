using CarRentalSystem.Core.DTOs;
using CarRentalSystem.Core.Entities;
using CarRentalSystem.Core.Interfaces;
using CarRentalSystem.Core.Common.Exceptions;
using CarRentalSystem.Core.Constants;
using Microsoft.Extensions.Logging;

namespace CarRentalSystem.API.Services.Bookings;

/// <summary>
/// Handles booking business operations.
/// </summary>
public class BookingService : IBookingService
{
    private readonly IRepositoryWrapper _repository;
    private readonly ILogger<BookingService> _logger;

    /// <summary>
    /// Initializes a new instance of BookingService.
    /// </summary>
    /// <param name="bookingRepository">Booking repository.</param>
    /// <param name="carRepository">Car repository.</param>
    /// <param name="logger">Logger instance.</param>
    public BookingService(
    IRepositoryWrapper repository,
    ILogger<BookingService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    /// <summary>
    /// Retrieves all bookings.
    /// </summary>
    /// <returns>Collection of bookings.</returns>

    public async Task<IEnumerable<BookingSummaryDto>>
    GetAllBookingsAsync()
    {
        _logger.LogInformation(
            "Retrieving all bookings");

        IEnumerable<Booking> bookings =
            await _repository.Bookings.GetAllAsync();

        return bookings.Select(b =>
            new BookingSummaryDto
            {
                Id = b.Id,

                BookingReferenceNumber =
                    b.BookingReferenceNumber,

                CustomerName =
                    b.User.Email,

                CarName =
                    $"{b.Car.Make} {b.Car.Model}",

                StartDate =
                    b.StartDate,

                EndDate =
                    b.EndDate,

                TotalCost =
                    b.TotalCost,

                BookingStatus =
                    b.BookingStatus
            });
    }

    /// <summary>
    /// Retrieves booking by identifier.
    /// </summary>
    /// <param name="id">Booking identifier.</param>
    /// <returns>Booking details if found.</returns>
    public async Task<BookingDetailDto> GetBookingByIdAsync(
        int id)
    {

        _logger.LogInformation(
            "Retrieving booking with Id {BookingId}",
            id);

        Booking booking =
            await GetBookingOrThrowAsync(id);

        return new BookingDetailDto
        {
            Id = booking.Id,

            BookingReferenceNumber =
                booking.BookingReferenceNumber,

            CustomerName =
                $"{booking.User.FirstName} {booking.User.LastName}",

            CustomerEmail =
                booking.User.Email,

            CarName =
                $"{booking.Car.Make} {booking.Car.Model}",

            BookingStatus =
                booking.BookingStatus,

            StartDate =
                booking.StartDate,

            EndDate =
                booking.EndDate,

            TotalDays =
                booking.TotalDays,

            TotalCost =
                booking.TotalCost,

            RentalStartDate =
                booking.RentalStartDate,

            ReturnDate =
                booking.ReturnDate
        };
    }

    /// <summary>
    /// Retrieves bookings for a specific user.
    /// </summary>
    /// <param name="userId">User identifier.</param>
    /// <returns>User bookings.</returns>

    public async Task<IEnumerable<MyBookingDto>> GetMyBookingsAsync(
    int userId)
    {
        return await _repository.Bookings.GetByUserIdAsync(userId);
    }

    /// <summary>
    /// Creates a new booking.
    /// </summary>
    /// <param name="bookingDto">Booking details.</param>
    /// <param name="userId">User identifier.</param>
    /// <returns>Created booking information.</returns>

    public async Task<BookingResponseDto> AddBookingAsync(
    BookingDto bookingDto,
    int userId)
    {

        _logger.LogInformation(
            "Creating booking for UserId {UserId}",
            userId);
        Car? car = await _repository.Cars.GetByIdAsync(
            bookingDto.CarId);

        if (car == null)
        {

            _logger.LogWarning(
                "Car not found. CarId {CarId}",
                bookingDto.CarId);

            throw new NotFoundException(
                BookingMessages.CarNotFound);
        }

        int totalDays =
    (bookingDto.EndDate - bookingDto.StartDate).Days;

        if (totalDays <= 0)
        {
            throw new BadRequestException(
                BookingMessages.InvalidBookingDates);
        }

        DateTime startDate =
            DateTime.SpecifyKind(
                bookingDto.StartDate,
                DateTimeKind.Utc);

        DateTime endDate =
            DateTime.SpecifyKind(
                bookingDto.EndDate,
                DateTimeKind.Utc);

        bool overlap =
            await _repository.Bookings
                .HasOverlappingBookingAsync(
                    bookingDto.CarId,
                    startDate,
                    endDate);

        if (overlap)
        {
            throw new ConflictException(
                BookingMessages.CarAlreadyBooked);
        }

        decimal totalCost =
            totalDays * car.RentalPricePerDay;

        Booking booking = new Booking
        {
            UserId = userId,
            CarId = bookingDto.CarId,
            StartDate = startDate,
            EndDate = endDate,
            TotalDays = totalDays,
            TotalCost = totalCost,
            BookingStatus = BookingStatusConstants.Pending,
            RentalStartDate = null,
            ReturnDate = null,
            BookingReferenceNumber =
        Guid.NewGuid().ToString("N")[..8].ToUpper()
        };

        await _repository.Bookings.AddAsync(booking);

        _logger.LogInformation(
            "Booking created successfully. BookingId {BookingId}",
            booking.Id);

        return new BookingResponseDto
        {
            Id = booking.Id,

            BookingReferenceNumber =
                booking.BookingReferenceNumber,

            BookingStatus =
                booking.BookingStatus,

            StartDate =
                booking.StartDate,

            EndDate =
                booking.EndDate,

            TotalDays =
                booking.TotalDays,

            TotalCost =
                booking.TotalCost
        };
    }

    /// <summary>
    /// Updates an existing booking.
    /// </summary>
    /// <param name="id">Booking identifier.</param>
    /// <param name="dto">Updated booking details.</param>
    public async Task UpdateBookingAsync(
    int id,
    BookingUpdateDto dto)
    {

        _logger.LogInformation(
            "Updating booking. Id {BookingId}",
            id);

        Booking existingBooking =
            await GetBookingOrThrowAsync(id);

        if (existingBooking.BookingStatus !=
            BookingStatusConstants.Pending)
        {
            throw new ConflictException(
                BookingMessages.OnlyPendingCanBeUpdated);
        }



        existingBooking.StartDate =
            DateTime.SpecifyKind(
            dto.StartDate,
            DateTimeKind.Utc);

        existingBooking.EndDate =
            DateTime.SpecifyKind(
                dto.EndDate,
                DateTimeKind.Utc);

        existingBooking.TotalDays =
            (existingBooking.EndDate -
             existingBooking.StartDate).Days;

        if (existingBooking.TotalDays <= 0)
        {
            throw new BadRequestException(
                BookingMessages.InvalidBookingDates);
        }

        Car? car =
    await _repository.Cars.GetByIdAsync(
        existingBooking.CarId);

        if (car == null)
        {
            throw new NotFoundException(
                BookingMessages.CarNotFound);
        }

        existingBooking.TotalCost =
            existingBooking.TotalDays *
            car.RentalPricePerDay;

        bool overlap =
            await _repository.Bookings
                .HasOverlappingBookingAsync(
                    existingBooking.CarId,
                    existingBooking.StartDate,
                    existingBooking.EndDate,
                    existingBooking.Id);

        if (overlap)
        {
            _logger.LogWarning(
                "Overlapping booking detected for CarId {CarId}",
                existingBooking.CarId);

            throw new ConflictException(
                BookingMessages.CarAlreadyBooked);
        }

        await _repository.Bookings.UpdateAsync(
            existingBooking);

        _logger.LogInformation(
            "Booking updated successfully. Id {BookingId}",
            id);
    }

    /// <summary>
    /// Deletes a booking.
    /// </summary>
    /// <param name="id">Booking identifier.</param>
    public async Task DeleteBookingAsync(int id)
    {

        _logger.LogInformation(
            "Deleting booking. Id {BookingId}",
            id);

        Booking booking =
            await GetBookingOrThrowAsync(id);

        if (booking.BookingStatus !=
            BookingStatusConstants.Pending)
        {
            throw new ConflictException(
                BookingMessages.OnlyPendingCanBeDeleted);
        }

        await _repository.Bookings.DeleteAsync(id);

        _logger.LogInformation(
            "Booking deleted successfully. Id {BookingId}",
            id);
    }

    /// <summary>
    /// Approves a booking.
    /// </summary>
    /// <param name="id">Booking identifier.</param>

    public async Task ApproveBookingAsync(int id)
    {
        _logger.LogInformation(
            "Approving booking. Id {BookingId}",
            id);

        Booking booking =
            await GetBookingOrThrowAsync(id);

        if (booking.BookingStatus !=
            BookingStatusConstants.Pending)
        {
            throw new ConflictException(
                BookingMessages.OnlyPendingCanBeApproved);
        }

        await _repository.Bookings.ApproveBookingAsync(id);

        _logger.LogInformation(
            "Booking approved successfully. Id {BookingId}",
            id);
    }

    /// <summary>
    /// Rejects a booking.
    /// </summary>
    /// <param name="id">Booking identifier.</param>
    public async Task RejectBookingAsync(int id)
    {
        _logger.LogInformation(
            "Rejecting booking. Id {BookingId}",
            id);

        Booking booking =
            await GetBookingOrThrowAsync(id);

        if (booking.BookingStatus !=
            BookingStatusConstants.Pending)
        {
            throw new ConflictException(
                BookingMessages.OnlyPendingCanBeRejected);
        }

        await _repository.Bookings.RejectBookingAsync(id);

        _logger.LogInformation(
            "Booking rejected successfully. Id {BookingId}",
            id);
    }

    /// <summary>
    /// Starts a rental.
    /// </summary>
    /// <param name="id">Booking identifier.</param>
    public async Task StartRentalAsync(int id)
    {
        _logger.LogInformation(
            "Starting rental. Id {BookingId}",
            id);

        Booking booking =
            await GetBookingOrThrowAsync(id);

        if (booking.BookingStatus !=
            BookingStatusConstants.Approved)
        {
            throw new ConflictException(
                BookingMessages.OnlyApprovedCanStartRental);
        }

        await _repository.Bookings.StartRentalAsync(id);

        _logger.LogInformation(
            "Rental started successfully. Id {BookingId}",
            id);
    }

    /// <summary>
    /// Completes a rental and returns the vehicle.
    /// </summary>
    /// <param name="id">Booking identifier.</param>
    public async Task ReturnCarAsync(int id)
    {
        _logger.LogInformation(
            "Returning car. Id {BookingId}",
            id);

        Booking booking =
            await GetBookingOrThrowAsync(id);

        if (booking.BookingStatus !=
            BookingStatusConstants.Active)
        {
            throw new ConflictException(
                BookingMessages.OnlyActiveCanBeReturned);
        }

        await _repository.Bookings.ReturnCarAsync(id);

        _logger.LogInformation(
            "Car returned successfully. Id {BookingId}",
            id);
    }

    /// <summary>
    /// Calculates booking cost.
    /// </summary>
    /// <param name="dto">Cost calculation request.</param>
    /// <returns>Calculated booking cost.</returns>
    public async Task<CalculateCostResponseDto> CalculateCostAsync(
    CalculateCostDto dto)
    {
        _logger.LogInformation(
            "Calculating rental cost for CarId {CarId}",
            dto.CarId);

        Car? car =
            await _repository.Cars.GetByIdAsync(
                dto.CarId);

        if (car == null)
        {
            _logger.LogWarning(
                "Car not found. CarId {CarId}",
                dto.CarId);

            throw new NotFoundException(
                BookingMessages.CarNotFound);
        }

        DateTime startDate =
            DateTime.SpecifyKind(
                dto.StartDate,
                DateTimeKind.Utc);

        DateTime endDate =
            DateTime.SpecifyKind(
                dto.EndDate,
                DateTimeKind.Utc);

        int totalDays =
            (endDate - startDate).Days;

        if (totalDays <= 0)
        {
            _logger.LogWarning(
                "Invalid booking dates for CarId {CarId}",
                dto.CarId);

            throw new BadRequestException(
                BookingMessages.InvalidBookingDates);
        }

        decimal totalCost =
            totalDays * car.RentalPricePerDay;

        _logger.LogInformation(
            "Rental cost calculated successfully for CarId {CarId}",
            dto.CarId);

        return new CalculateCostResponseDto
        {
            CarId = dto.CarId,
            RentalPricePerDay = car.RentalPricePerDay,
            TotalDays = totalDays,
            TotalCost = totalCost
        };
    }

    /// <summary>
    /// Retrieves a booking or throws an exception if not found.
    /// </summary>
    /// <param name="bookingId">Booking identifier.</param>
    /// <returns>Booking entity.</returns>
    private async Task<Booking> GetBookingOrThrowAsync(
    int bookingId)
    {
        Booking? booking =
            await _repository.Bookings.GetByIdAsync(
                bookingId);

        if (booking == null)
        {
            _logger.LogWarning(
                "Booking not found. Id {BookingId}",
                bookingId);

            throw new NotFoundException(
                BookingMessages.BookingNotFound);
        }

        return booking;
    }
}

