using CarRentalSystem.Core.Entities;
using CarRentalSystem.Core.Interfaces;
using CarRentalSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CarRentalSystem.Infrastructure.Repositories;

/// <summary>
/// Repository for managing car-related database operations.
/// </summary>
public class CarRepository : ICarRepository
{
    private readonly ApplicationDbContext _context;

    /// <summary>
    /// Initializes a new instance of the CarRepository.
    /// </summary>
    /// <param name="context">Database context.</param>
    public CarRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Retrieves all cars.
    /// </summary>
    public async Task<IEnumerable<Car>> GetAllAsync()
    {
        return await _context.Cars
            .AsNoTracking()
            .ToListAsync();
    }

    /// <summary>
    /// Retrieves a car by its identifier.
    /// </summary>
    /// <param name="id">Car identifier.</param>
    /// <returns>Car if found; otherwise null.</returns>
    public async Task<Car?> GetByIdAsync(int id)
    {
        return await _context.Cars.FindAsync(id);
    }

    /// <summary>
    /// Retrieves all available cars.
    /// </summary>
    /// <returns>Collection of available cars.</returns>

    public async Task<IEnumerable<Car>> GetAvailableCarsAsync()
    {
        return await _context.Cars
            .AsNoTracking()
            .Where(c => c.IsAvailable)
            .ToListAsync();
    }

    /// <summary>
    /// Retrieves the most popular available cars based on booking count.
    /// </summary>
    /// <returns>Top booked cars.</returns>

    public async Task<IEnumerable<Car>> GetPopularCarsAsync()
    {
        return await _context.Cars
            .AsNoTracking()
            .Include(c => c.Bookings)
            .Where(c => c.IsAvailable)
            .OrderByDescending(c => c.Bookings.Count)
            .Take(5)
            .ToListAsync();
    }

    /// <summary>
    /// Checks whether a registration number already exists.
    /// </summary>
    /// <param name="registrationNumber">Vehicle registration number.</param>
    /// <returns>True if exists; otherwise false.</returns>

    public async Task<bool> RegistrationNumberExistsAsync(
    string registrationNumber)
    {
        return await _context.Cars.AnyAsync(
            c => c.RegistrationNumber == registrationNumber);
    }

    /// <summary>
    /// Adds a new car.
    /// </summary>
    /// <param name="car">Car entity.</param>

    public async Task AddAsync(Car car)
    {
        await _context.Cars.AddAsync(car);
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Updates an existing car.
    /// </summary>
    /// <param name="car">Car entity.</param>

    public async Task UpdateAsync(Car car)
    {
        _context.Cars.Update(car);
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Deletes a car by identifier.
    /// </summary>
    /// <param name="id">Car identifier.</param>

    public async Task DeleteAsync(int id)
    {
        var car = await _context.Cars.FindAsync(id);

        if (car != null)
        {
            _context.Cars.Remove(car);
            await _context.SaveChangesAsync();
        }
    }
}