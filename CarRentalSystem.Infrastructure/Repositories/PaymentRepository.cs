using CarRentalSystem.Core.Entities;
using CarRentalSystem.Core.Interfaces;
using CarRentalSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CarRentalSystem.Infrastructure.Repositories;


/// <summary>
/// Repository implementation for payment operations.
/// </summary>
public class PaymentRepository : IPaymentRepository
{
    private readonly ApplicationDbContext _context;

    /// <summary>
    /// Initializes a new instance of the PaymentRepository.
    /// </summary>
    /// <param name="context">Database context.</param>
    public PaymentRepository(
        ApplicationDbContext context)
    {
        _context = context;
    }


    /// <summary>
    /// Adds a new payment.
    /// </summary>
    /// <param name="payment">Payment entity.</param>
    public async Task AddAsync(Payment payment)
    {
        await _context.Payments.AddAsync(payment);
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Retrieves all payments.
    /// </summary>
    /// <returns>Collection of payments.</returns>
    public async Task<IEnumerable<Payment>> GetAllAsync()
    {
        return await _context.Payments
            .AsNoTracking()
            .Include(p => p.Booking)
                .ThenInclude(b => b.User)
            .Include(p => p.Booking)
                .ThenInclude(b => b.Car)
            .ToListAsync();
    }

    /// <summary>
    /// Retrieves payment by identifier.
    /// </summary>
    /// <param name="id">Payment identifier.</param>
    /// <returns>Payment if found.</returns>
    public async Task<Payment?> GetByIdAsync(int id)
    {
        return await _context.Payments
            .AsNoTracking()
            .Include(p => p.Booking)
                .ThenInclude(b => b.User)
            .Include(p => p.Booking)
                .ThenInclude(b => b.Car)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    /// <summary>
    /// Retrieves payment by booking identifier.
    /// </summary>
    /// <param name="bookingId">Booking identifier.</param>
    /// <returns>Payment if found.</returns>
    public async Task<Payment?> GetByBookingIdAsync(int bookingId)
    {
        return await _context.Payments
            .AsNoTracking()
            .Include(p => p.Booking)
                .ThenInclude(b => b.User)
            .Include(p => p.Booking)
                .ThenInclude(b => b.Car)
            .FirstOrDefaultAsync(p => p.BookingId == bookingId);
    }

    /// <summary>
    /// Updates an existing payment.
    /// </summary>
    /// <param name="payment">Payment entity.</param>
    public async Task UpdateAsync(Payment payment)
    {
        _context.Payments.Update(payment);
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Deletes a payment.
    /// </summary>
    /// <param name="id">Payment identifier.</param>
    public async Task DeleteAsync(int id)
    {
        Payment? payment =
            await _context.Payments.FindAsync(id);

        if (payment != null)
        {
            _context.Payments.Remove(payment);
            await _context.SaveChangesAsync();
        }
    }

    /// <summary>
    /// Retrieves payments for a specific user.
    /// </summary>
    /// <param name="userId">User identifier.</param>
    /// <returns>User payments.</returns>
    public async Task<IEnumerable<Payment>> GetPaymentsByUserIdAsync(int userId)
    {
        return await _context.Payments
            .AsNoTracking()
            .Include(p => p.Booking)
                .ThenInclude(b => b.User)
            .Include(p => p.Booking)
                .ThenInclude(b => b.Car)
            .Where(p => p.Booking.UserId == userId)
            .ToListAsync();
    }
}