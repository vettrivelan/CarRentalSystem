using CarRentalSystem.Core.DTOs;
using CarRentalSystem.Core.Entities;
using CarRentalSystem.Core.Interfaces;
using System.Security.Cryptography;
using System.Text;
using AutoMapper;

namespace CarRentalSystem.API.Services.Users;

/// <summary>
/// Provides user management business operations.
/// </summary>
public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<UserService> _logger;

    /// <summary>
    /// Initializes a new instance of the UserService.
    /// </summary>
    /// <param name="userRepository">
    /// User repository.
    /// </param>
    /// <param name="mapper">
    /// AutoMapper instance.
    /// </param>
    /// <param name="logger">
    /// Logger instance.
    /// </param>
    public UserService(
    IUserRepository userRepository,
    IMapper mapper,
    ILogger<UserService> logger)
    {
        _userRepository = userRepository;
        _mapper = mapper;
        _logger = logger;
    }

    /// <summary>
    /// Retrieves paginated users with optional search.
    /// </summary>
    public async Task<PagedResponseDto<UserDto>> GetAllAsync(
        string? searchTerm,
        int pageNumber,
        int pageSize)
    {
        _logger.LogInformation(
            "Retrieving users. PageNumber {PageNumber}, PageSize {PageSize}",
            pageNumber,
            pageSize);

        IEnumerable<User> users =
            await _userRepository.GetUsersAsync(
                searchTerm,
                pageNumber,
                pageSize);

        return new PagedResponseDto<UserDto>
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            Data = _mapper.Map<IEnumerable<UserDto>>(users)
           
        };
    }

    /// <summary>
    /// Retrieves a user by identifier.
    /// </summary>
    public async Task<UserDto?> GetByIdAsync(int id)
    {
        _logger.LogInformation(
            "Retrieving user. Id {UserId}",
            id);

        User? user =
            await _userRepository.GetByIdAsync(id);

        if (user == null)
        {
            _logger.LogWarning(
                "User not found. Id {UserId}",
                id);

            return null;
        }

        return _mapper.Map<UserDto>(user);
    }

    /// <summary>
    /// Retrieves the profile of a user.
    /// </summary>
    public async Task<UserProfileDto?> GetProfileAsync(
    int userId)
    {
        _logger.LogInformation(
            "Retrieving profile. UserId {UserId}",
            userId);

        User? user =
            await _userRepository.GetByIdAsync(userId);

        if (user == null)
        {
            _logger.LogWarning(
                "Profile not found. UserId {UserId}",
                userId);

            return null;
        }

        return _mapper.Map<UserProfileDto>(user);
    }

    /// <summary>
    /// Updates user information.
    /// </summary>
    public async Task<bool> UpdateAsync(
    int id,
    UpdateUserDto dto)
    {
        _logger.LogInformation(
            "Updating user. Id {UserId}",
            id);

        User? user =
            await _userRepository.GetByIdAsync(id);

        if (user == null)
        {
            _logger.LogWarning(
                "User not found for update. Id {UserId}",
                id);

            return false;
        }

        user.FirstName = dto.FirstName;
        user.LastName = dto.LastName;
        user.PhoneNumber = dto.PhoneNumber;
        user.AddressLine1 = dto.AddressLine1;
        user.AddressLine2 = dto.AddressLine2;
        user.City = dto.City;
        user.State = dto.State;
        user.PostalCode = dto.PostalCode;
        user.Country = dto.Country;

        await _userRepository.UpdateAsync(user);

        _logger.LogInformation(
            "User updated successfully. Id {UserId}",
            id);

        return true;
    }

    /// <summary>
    /// Deletes a user.
    /// </summary>
    public async Task<bool> DeleteAsync(int id)
    {
        _logger.LogInformation(
            "Deleting user. Id {UserId}",
            id);

        User? user =
            await _userRepository.GetByIdAsync(id);

        if (user == null)
        {
            _logger.LogWarning(
                "User not found for deletion. Id {UserId}",
                id);

            return false;
        }

        await _userRepository.DeleteAsync(id);

        _logger.LogInformation(
            "User deleted successfully. Id {UserId}",
            id);

        return true;
    }

    /// <summary>
    /// Changes the user's password.
    /// </summary>
    public async Task<bool> ChangePasswordAsync(
    string email,
    ChangePasswordDto dto)
    {
        _logger.LogInformation(
            "Changing password for Email {Email}",
            email);

        User? user =
            await _userRepository.GetByEmailAsync(email);

        if (user == null || user.UserSecret == null)
        {
            _logger.LogWarning(
                "User not found for password change. Email {Email}",
                email);

            return false;
        }

        using SHA256 sha256 = SHA256.Create();

        string currentPasswordHash =
            Convert.ToBase64String(
                sha256.ComputeHash(
                    Encoding.UTF8.GetBytes(
                        dto.CurrentPassword)));

        if (user.UserSecret.PasswordHash != currentPasswordHash)
        {
            _logger.LogWarning(
                "Invalid current password for Email {Email}",
                email);

            return false;
        }

        string newPasswordHash =
            Convert.ToBase64String(
                sha256.ComputeHash(
                    Encoding.UTF8.GetBytes(
                        dto.NewPassword)));

        user.UserSecret.PasswordHash =
            newPasswordHash;

        await _userRepository.UpdateAsync(user);

        _logger.LogInformation(
            "Password changed successfully for Email {Email}",
            email);

        return true;
    }
}
