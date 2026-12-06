using CarRentalSystem.Core.DTOs;
using CarRentalSystem.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using CarRentalSystem.Core.Common.Constants;


namespace CarRentalSystem.API.Controllers;

/// <summary>
/// Manages user related operations such as
/// retrieving, updating, deleting users
/// and viewing user profiles.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ILogger<UsersController> _logger;

    /// <summary>
    /// Initializes a new instance of the UsersController.
    /// </summary>
    /// <param name="userService">
    /// User service.
    /// </param>
    public UsersController(
    IUserService userService,
    ILogger<UsersController> logger)
    {
        _userService = userService;
        _logger = logger;
    }

    /// <summary>
    /// Get users with optional search and pagination.
    /// Example:
    /// /api/users?searchTerm=vettri&pageNumber=1&pageSize=10
    /// </summary>
    [Authorize(Roles = Roles.Admin)]
    [HttpGet]
    [ProducesResponseType(
    typeof(PagedResponseDto<UserDto>),
    StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<PagedResponseDto<UserDto>>> GetUsers(
        string? searchTerm,
        int pageNumber = 1,
        int pageSize = 10)
    {
        _logger.LogInformation(
            "Retrieving users");

        PagedResponseDto<UserDto> users = 
            await _userService.GetAllAsync(
                searchTerm,
                pageNumber,
                pageSize);

        return Ok(users);
    }

    /// <summary>
    /// Get user by id.
    /// </summary>
    [Authorize(Roles = Roles.Admin)]
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetUserById(int id)
    {
        UserDto? user =
            await _userService.GetByIdAsync(id);

        if (user == null)
        {
            return NotFound(new ErrorResponseDto
            {
                Message = UserMessages.UserNotFound
            });
        }

        return Ok(user);
    }

    /// <summary>
    /// Update user details.
    /// </summary>
    [Authorize(
    Roles = Roles.Admin + "," + Roles.Customer)]
    [HttpPut("{id}")]
    [ProducesResponseType(
    typeof(SuccessResponseDto),
    StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> UpdateUser(
    int id,
    UpdateUserDto dto)
    {
        _logger.LogInformation(
            "Updating user. UserId {UserId}",
            id);

        string? role =
            User.FindFirst(ClaimTypes.Role)?.Value;

        string? userIdValue =
            User.FindFirst(ClaimTypes.NameIdentifier)?
            .Value;

        bool isValidUserId =
            int.TryParse(
                userIdValue,
                out int currentUserId);

        if (!isValidUserId)
        {
            return Unauthorized(
                new ErrorResponseDto
                {
                    Message = UserMessages.InvalidUserToken
                });
        }

        if (role == Roles.Customer &&
            currentUserId != id)
        {
            return Forbid();
        }

        bool result =
            await _userService.UpdateAsync(
                id,
                dto);

        if (!result)
        {
            return NotFound(new ErrorResponseDto
            {
                Message = UserMessages.UserNotFound
            });
        }

        _logger.LogInformation(
            "User updated successfully. UserId {UserId}",
            id);

        return Ok(new SuccessResponseDto
        {
            Message = UserMessages.UserUpdatedSuccessfully
        });
    }

    /// <summary>
    /// Delete user.
    /// </summary>
    [Authorize(Roles = Roles.Admin)]
    [HttpDelete("{id}")]
    [ProducesResponseType(
    typeof(SuccessResponseDto),
    StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> DeleteUser(int id)
    {
        _logger.LogInformation(
            "Deleting user. UserId {UserId}",
            id);

        bool result =
            await _userService.DeleteAsync(id);

        if (!result)
        {
            return NotFound(new ErrorResponseDto
            {
                Message = UserMessages.UserNotFound
            });
        }

        _logger.LogInformation(
            "User deleted successfully. UserId {UserId}",
            id);

        return Ok(new SuccessResponseDto
        {
            Message = UserMessages.UserDeletedSuccessfully
        });
    }


    /// <summary>
    /// Get logged in user profile.
    /// </summary>
    [HttpGet("profile")]
    [ProducesResponseType(typeof(UserProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProfile()
    {
        _logger.LogInformation(
            "Retrieving current user profile");

        Claim? userIdClaim =
            User.FindFirst(ClaimTypes.NameIdentifier);

        if (userIdClaim == null)
        {
            return Unauthorized(new ErrorResponseDto
            {
                Message = UserMessages.UserNotAuthenticated
            });
        }

        bool isValidUserId =
            int.TryParse(
                userIdClaim.Value,
                out int userId);

        if (!isValidUserId)
        {
            return Unauthorized(
                new ErrorResponseDto
                {
                    Message = UserMessages.InvalidUserToken
                });
        }

        UserProfileDto? user =
            await _userService.GetProfileAsync(userId);

        if (user == null)
        {
            return NotFound(new ErrorResponseDto
            {
                Message = UserMessages.UserProfileNotFound
            });
        }

        return Ok(user);
    }

    
}