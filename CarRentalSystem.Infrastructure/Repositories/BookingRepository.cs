using CarRentalSystem.Core.Entities;
using CarRentalSystem.Core.Interfaces;
using CarRentalSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using CarRentalSystem.Core.DTOs;
using CarRentalSystem.Core.Constants;

namespace CarRentalSystem.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for booking operations.
/// </summary>
public class BookingRepository : IBookingRepository
{
    private readonly ApplicationDbContext _context;

    /// <summary>
    /// Initializes a new instance of BookingRepository.
    /// </summary>
    /// <param name="context">Database context.</param>
    public BookingRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Retrieves all bookings.
    /// </summary>
    /// <returns>Collection of bookings.</returns>

    public async Task<IEnumerable<Booking>> GetAllAsync()
    {
        return await _context.Bookings
            .AsNoTracking()
            .Include(b => b.User)
            .Include(b => b.Car)
            .Include(b => b.Payment)
            .ToListAsync();
    }

    /// <summary>
    /// Retrieves a booking by identifier.
    /// </summary>
    /// <param name="id">Booking identifier.</param>
    /// <returns>Booking if found.</returns>

    public async Task<Booking?> GetByIdAsync(int id)
    {
        return await _context.Bookings
            .AsNoTracking()
            .Include(b => b.User)
            .Include(b => b.Car)
            .Include(b => b.Payment)
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    /// <summary>
    /// Retrieves bookings for a specific user.
    /// </summary>
    /// <param name="userId">User identifier.</param>
    /// <returns>User bookings.</returns>

    public async Task<IEnumerable<MyBookingDto>> GetByUserIdAsync(int userId)
    {
        return await _context.Bookings
            .AsNoTracking()
            .Where(b => b.UserId == userId)
            .Select(b => new MyBookingDto
            {
                Id = b.Id,
                BookingReferenceNumber = b.BookingReferenceNumber,
                CarName = b.Car.Make + " " + b.Car.Model,
                StartDate = b.StartDate,
                EndDate = b.EndDate,
                TotalCost = b.TotalCost,
                BookingStatus = b.BookingStatus
            })
            .ToListAsync();
    }

    /// <summary>
    /// Adds a new booking.
    /// </summary>
    /// <param name="booking">Booking entity.</param>

    public async Task AddAsync(Booking booking)
    {
        await _context.Bookings.AddAsync(booking);
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Updates an existing booking.
    /// </summary>
    /// <param name="booking">Booking entity.</param>

    public async Task UpdateAsync(Booking booking)
    {
        _context.Bookings.Update(booking);
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Checks whether a booking overlaps with existing bookings.
    /// </summary>
    /// <param name="carId">Car identifier.</param>
    /// <param name="startDate">Rental start date.</param>
    /// <param name="endDate">Rental end date.</param>
    /// <returns>True if overlap exists.</returns>
    public async Task<bool> HasOverlappingBookingAsync(
    int carId,
    DateTime startDate,
    DateTime endDate,
    int? excludeBookingId = null)
    {
        return await _context.Bookings
            .AsNoTracking()
            .AnyAsync(b =>
                b.CarId == carId &&
                (!excludeBookingId.HasValue ||
                 b.Id != excludeBookingId.Value) &&
                b.BookingStatus != BookingStatusConstants.Rejected &&
                b.BookingStatus != BookingStatusConstants.Completed &&
                startDate < b.EndDate &&
                endDate > b.StartDate);
    }

    /// <summary>
    /// Deletes a booking.
    /// </summary>
    /// <param name="id">Booking identifier.</param>

    public async Task DeleteAsync(int id)
    {
        Booking? booking =
            await _context.Bookings.FindAsync(id);

        if (booking != null)
        {
            _context.Bookings.Remove(booking);
            await _context.SaveChangesAsync();
        }
    }

    /// <summary>
    /// Approves a booking.
    /// </summary>
    /// <param name="id">Booking identifier.</param>

    public async Task ApproveBookingAsync(int id)
    {
        Booking? booking =
            await _context.Bookings.FindAsync(id);

        if (booking != null)
        {
            booking.BookingStatus =
                BookingStatusConstants.Approved;

            await _context.SaveChangesAsync();
        }
    }

    /// <summary>
    /// Rejects a booking.
    /// </summary>
    /// <param name="id">Booking identifier.</param>

    public async Task RejectBookingAsync(int id)
    {
        Booking? booking =
            await _context.Bookings.FindAsync(id);

        if (booking != null)
        {
            booking.BookingStatus =
                BookingStatusConstants.Rejected;

            await _context.SaveChangesAsync();
        }
    }

    /// <summary>
    /// Starts a rental.
    /// </summary>
    /// <param name="id">Booking identifier.</param>

    public async Task StartRentalAsync(int id)
    {
        Booking? booking =
            await _context.Bookings.FindAsync(id);

        if (booking != null)
        {
            booking.BookingStatus =
                BookingStatusConstants.Active;
            booking.RentalStartDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();
        }
    }

    /// <summary>
    /// Completes a rental and returns the vehicle.
    /// </summary>
    /// <param name="id">Booking identifier.</param>

    public async Task ReturnCarAsync(int id)
    {
        Booking? booking =
            await _context.Bookings.FindAsync(id);

        if (booking != null)
        {
            booking.BookingStatus =
                BookingStatusConstants.Completed;
            booking.ReturnDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();
        }
    }
}