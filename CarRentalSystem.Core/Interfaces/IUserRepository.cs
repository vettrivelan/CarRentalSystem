using CarRentalSystem.Core.Entities;

namespace CarRentalSystem.Core.Interfaces;

/// <summary>
/// Provides user repository operations.
/// </summary>
public interface IUserRepository
{
    /// <summary>
    /// Retrieves a user by identifier.
    /// </summary>
    /// <param name="id">User identifier.</param>
    /// <returns>User if found.</returns>
    Task<User?> GetByIdAsync(int id);

    /// <summary>
    /// Retrieves a user by email address.
    /// </summary>
    /// <param name="email">User email.</param>
    /// <returns>User if found.</returns>
    Task<User?> GetByEmailAsync(string email);

    /// <summary>
    /// Retrieves all users.
    /// </summary>
    /// <returns>Collection of users.</returns>
    Task<IEnumerable<User>> GetAllAsync();

    /// <summary>
    /// Adds a new user.
    /// </summary>
    /// <param name="user">User entity.</param>
    Task AddAsync(User user);

    /// <summary>
    /// Updates an existing user.
    /// </summary>
    /// <param name="user">User entity.</param>
    Task UpdateAsync(User user);

    /// <summary>
    /// Deletes a user.
    /// </summary>
    /// <param name="id">User identifier.</param>
    Task DeleteAsync(int id);

    /// <summary>
    /// Retrieves user secret information.
    /// </summary>
    /// <param name="userId">User identifier.</param>
    /// <returns>User secret if found.</returns>
    Task<UserSecret?> GetUserSecretAsync(int userId);

    /// <summary>
    /// Adds user secret information.
    /// </summary>
    /// <param name="userSecret">User secret entity.</param>
    Task AddUserSecretAsync(UserSecret userSecret);

    /// <summary>
    /// Updates user secret information.
    /// </summary>
    /// <param name="userSecret">User secret entity.</param>
    Task UpdateUserSecretAsync(UserSecret userSecret);

    /// <summary>
    /// Retrieves paginated users.
    /// </summary>
    /// <param name="searchTerm">Search term.</param>
    /// <param name="pageNumber">Page number.</param>
    /// <param name="pageSize">Page size.</param>
    /// <returns>Collection of users.</returns>
    Task<IEnumerable<User>> GetUsersAsync(
        string? searchTerm,
        int pageNumber,
        int pageSize);

    /// <summary>
    /// Saves pending changes.
    /// </summary>
    Task SaveChangesAsync();
}