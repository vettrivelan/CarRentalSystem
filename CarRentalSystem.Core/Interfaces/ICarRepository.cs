using CarRentalSystem.Core.Entities;

namespace CarRentalSystem.Core.Interfaces;

/// <summary>
/// Defines data access operations for cars.
/// </summary>
public interface ICarRepository
{
    /// <summary>
    /// Retrieves all cars.
    /// </summary>
    Task<IEnumerable<Car>> GetAllAsync();

    /// <summary>
    /// Retrieves a car by identifier.
    /// </summary>
    /// <param name="id">Car identifier.</param>
    Task<Car?> GetByIdAsync(int id);

    /// <summary>
    /// Retrieves all available cars.
    /// </summary>
    Task<IEnumerable<Car>> GetAvailableCarsAsync();

    /// <summary>
    /// Retrieves the most popular cars.
    /// </summary>
    Task<IEnumerable<Car>> GetPopularCarsAsync();

    /// <summary>
    /// Checks whether a registration number exists.
    /// </summary>
    /// <param name="registrationNumber">Vehicle registration number.</param>
    Task<bool> RegistrationNumberExistsAsync(
        string registrationNumber);

    /// <summary>
    /// Adds a new car.
    /// </summary>
    /// <param name="car">Car entity.</param>
    Task AddAsync(Car car);

    /// <summary>
    /// Updates an existing car.
    /// </summary>
    /// <param name="car">Car entity.</param>
    Task UpdateAsync(Car car);

    /// <summary>
    /// Deletes a car.
    /// </summary>
    /// <param name="id">Car identifier.</param>
    Task DeleteAsync(int id);
}