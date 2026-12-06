using CarRentalSystem.Core.Entities;
using CarRentalSystem.Core.Interfaces;
using CarRentalSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CarRentalSystem.Infrastructure.Repositories;

/// <summary>
/// Repository for feedback data access operations.
/// </summary>
public class FeedbackRepository : IFeedbackRepository
{
    private readonly ApplicationDbContext _context;

    /// <summary>
    /// Initializes a new instance of the FeedbackRepository class.
    /// </summary>
    /// <param name="context">
    /// Database context instance.
    /// </param>
    public FeedbackRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Retrieves a feedback by identifier.
    /// </summary>
    /// <param name="id">
    /// Unique identifier of the feedback.
    /// </param>
    /// <returns>
    /// The feedback if found; otherwise null.
    /// </returns>

    public async Task<Feedback?> GetByIdAsync(int id)
    {
        return await _context.Feedbacks
            .AsNoTracking()
            .Include(f => f.User)
            .Include(f => f.Car)
            .FirstOrDefaultAsync(f => f.Id == id);
    }

    /// <summary>
    /// Retrieves all feedback records.
    /// </summary>
    /// <returns>
    /// Collection of feedback records.
    /// </returns>
    public async Task<IEnumerable<Feedback>> GetAllAsync()
    {
        return await _context.Feedbacks
            .AsNoTracking()
            .Include(f => f.User)
            .Include(f => f.Car)
            .ToListAsync();
    }

    /// <summary>
    /// Retrieves feedback records for a car.
    /// </summary>
    /// <param name="carId">
    /// Unique identifier of the car.
    /// </param>
    /// <returns>
    /// Collection of feedback records.
    /// </returns>

    public async Task<IEnumerable<Feedback>> GetByCarIdAsync(int carId)
    {
        return await _context.Feedbacks
            .AsNoTracking()
            .Include(f => f.User)
            .Where(f => f.CarId == carId)
            .ToListAsync();
    }

    /// <summary>
    /// Retrieves feedback records for a user.
    /// </summary>
    /// <param name="userId">
    /// Unique identifier of the user.
    /// </param>
    /// <returns>
    /// Collection of feedback records.
    /// </returns>

    public async Task<IEnumerable<Feedback>> GetByUserIdAsync(int userId)
    {
        return await _context.Feedbacks
            .AsNoTracking()
            .Include(f => f.Car)
            .Where(f => f.UserId == userId)
            .ToListAsync();
    }

    /// <summary>
    /// Checks whether feedback already exists for a booking.
    /// </summary>
    /// <param name="bookingId">
    /// Booking identifier.
    /// </param>
    /// <returns>
    /// True if feedback exists; otherwise false.
    /// </returns>
    public async Task<bool> ExistsByBookingIdAsync(
        int bookingId)
    {
        return await _context.Feedbacks
            .AnyAsync(f => f.BookingId == bookingId);
    }

    /// <summary>
    /// Adds a new feedback record.
    /// </summary>
    /// <param name="feedback">
    /// Feedback entity to add.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation.
    /// </returns>
    public async Task AddAsync(Feedback feedback)
    {
        await _context.Feedbacks.AddAsync(feedback);
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Updates an existing feedback record.
    /// </summary>
    /// <param name="feedback">
    /// Feedback entity to update.
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation.
    /// </returns>
    public async Task UpdateAsync(Feedback feedback)
    {
        _context.Feedbacks.Update(feedback);
        await _context.SaveChangesAsync();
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

    public async Task DeleteAsync(int id)
    {
        Feedback? feedback =
            await _context.Feedbacks.FindAsync(id);

        if (feedback != null)
        {
            _context.Feedbacks.Remove(feedback);
            await _context.SaveChangesAsync();
        }
    }
}