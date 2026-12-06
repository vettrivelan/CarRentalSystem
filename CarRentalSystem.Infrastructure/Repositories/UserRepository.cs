using CarRentalSystem.Core.Entities;
using CarRentalSystem.Core.Interfaces;
using CarRentalSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CarRentalSystem.Infrastructure.Repositories;


/// <summary>
/// Repository implementation for user operations.
/// </summary>
public class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _context;

    /// <summary>
    /// Initializes a new instance of UserRepository.
    /// </summary>
    /// <param name="context">Database context.</param>
    public UserRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Retrieves all active users.
    /// </summary>
    /// <returns>Collection of users.</returns>
    public async Task<IEnumerable<User>> GetAllAsync()
    {
        return await _context.Users
            .AsNoTracking()
            .Where(u => u.IsActive)
            .ToListAsync();
    }

    /// <summary>
    /// Retrieves a user by identifier.
    /// </summary>
    /// <param name="id">User identifier.</param>
    /// <returns>User if found.</returns>

    public async Task<User?> GetByIdAsync(int id)
    {
        return await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(
                u => u.Id == id && u.IsActive);
    }

    /// <summary>
    /// Retrieves a user by email address.
    /// </summary>
    /// <param name="email">User email.</param>
    /// <returns>User if found.</returns>
    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _context.Users
            .AsNoTracking()
            .Include(x => x.UserSecret)
            .FirstOrDefaultAsync(x => x.Email == email);
    }

    /// <summary>
    /// Adds a new user.
    /// </summary>
    /// <param name="user">User entity.</param>
    public async Task AddAsync(User user)
    {
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Updates an existing user.
    /// </summary>
    /// <param name="user">User entity.</param>

    public async Task UpdateAsync(User user)
    {
        _context.Users.Update(user);
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Soft deletes a user.
    /// </summary>
    /// <param name="id">User identifier.</param>
    public async Task DeleteAsync(int id)
    {
        User? user =
            await _context.Users.FindAsync(id);

        if (user != null)
        {
            user.IsActive = false;
            await _context.SaveChangesAsync();
        }
    }

    /// <summary>
    /// Retrieves user secret information.
    /// </summary>
    /// <param name="userId">User identifier.</param>
    /// <returns>User secret if found.</returns>
    public async Task<UserSecret?> GetUserSecretAsync(int userId)
    {
        return await _context.UserSecrets
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.UserId == userId);
    }

    /// <summary>
    /// Adds user secret information.
    /// </summary>
    /// <param name="userSecret">User secret entity.</param>
    public async Task AddUserSecretAsync(
    UserSecret userSecret)
    {
        await _context.UserSecrets.AddAsync(
            userSecret);
    }

    /// <summary>
    /// Updates user secret information.
    /// </summary>
    /// <param name="userSecret">User secret entity.</param>
    public Task UpdateUserSecretAsync(
        UserSecret userSecret)
    {
        _context.UserSecrets.Update(
            userSecret);

        return Task.CompletedTask;
    }

    /// <summary>
    /// Saves pending changes.
    /// </summary>
    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Retrieves paginated users.
    /// </summary>
    /// <param name="searchTerm">Search term.</param>
    /// <param name="pageNumber">Page number.</param>
    /// <param name="pageSize">Page size.</param>
    /// <returns>Collection of users.</returns>

    public async Task<IEnumerable<User>> GetUsersAsync(
    string? searchTerm,
    int pageNumber,
    int pageSize)
    {
        IQueryable<User> query =
            _context.Users
                .AsNoTracking()
                .Where(u => u.IsActive);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(u =>
                u.FirstName.Contains(searchTerm) ||
                u.LastName.Contains(searchTerm) ||
                u.Email.Contains(searchTerm));
        }

        return await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }
}
