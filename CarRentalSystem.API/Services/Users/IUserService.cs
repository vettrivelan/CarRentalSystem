using CarRentalSystem.Core.DTOs;

namespace CarRentalSystem.Core.Interfaces;

/// <summary>
/// Defines user management operations.
/// </summary>
public interface IUserService
{
    /// <summary>
    /// Retrieves paginated users.
    /// </summary>
    Task<PagedResponseDto<UserDto>> GetAllAsync(
        string? searchTerm,
        int pageNumber,
        int pageSize);

    /// <summary>
    /// Retrieves user by identifier.
    /// </summary>
    Task<UserDto?> GetByIdAsync(int id);

    /// <summary>
    /// Retrieves logged in user profile.
    /// </summary>
    Task<UserProfileDto?> GetProfileAsync(int userId);

    /// <summary>
    /// Updates user information.
    /// </summary>
    Task<bool> UpdateAsync(
        int id,
        UpdateUserDto dto);

    /// <summary>
    /// Deletes a user.
    /// </summary>
    Task<bool> DeleteAsync(int id);

    /// <summary>
    /// Changes user password.
    /// </summary>
    Task<bool> ChangePasswordAsync(
        string email,
        ChangePasswordDto dto);
}