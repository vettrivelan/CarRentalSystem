using CarRentalSystem.Core.DTOs;
using CarRentalSystem.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CarRentalSystem.API.Controllers;

/// <summary>
/// Handles authentication and account management operations.
/// </summary>
[ApiController]
[Route("api/[controller]")]

public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;

    /// <summary>
    /// Initializes a new instance of AuthController.
    /// </summary>
    /// <param name="authService">Authentication service.</param>

    public AuthController(
    IAuthService authService,
    ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    /// <summary>
    /// Register a new user
    /// </summary>
    /// <param name="request">Registration details</param>
    /// <returns>Registered user information</returns>
    [HttpPost("register")]
    [ProducesResponseType(typeof(RegisterResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Register(
    RegisterRequestDto request)
    {
        _logger.LogInformation(
            "User registration request for {Email}",
            request.Email);

        RegisterResponseDto result =
            await _authService.RegisterAsync(request);

        _logger.LogInformation(
            "User registered successfully for {Email}",
            request.Email);

        return StatusCode(
             StatusCodes.Status201Created,
             result);
    }

    /// <summary>
    /// Authenticate user and generate JWT token
    /// </summary>
    /// <param name="request">Login credentials</param>
    /// <returns>JWT token and user details</returns>
    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(
    typeof(ErrorResponseDto),
    StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Login(
    LoginRequestDto request)
    {
        _logger.LogInformation(
            "Login request for {Email}",
            request.Email);

        LoginResponseDto result =
            await _authService.LoginAsync(request);

        _logger.LogDebug(
            "Login successful for {Email}",
            request.Email);

        return Ok(result);
    }

    /// <summary>
    /// Get current logged-in user details
    /// </summary>
    /// <returns>Authenticated user information</returns>
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(typeof(CurrentUserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(
    typeof(ErrorResponseDto),
    StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status500InternalServerError)]
    public IActionResult Me()
    {
        Claim? userIdClaim =
            User.FindFirst(ClaimTypes.NameIdentifier);

        if (userIdClaim == null ||
            !int.TryParse(userIdClaim.Value, out int userId))
        {
            return Unauthorized(
                new ErrorResponseDto
                {
                    Message = "User is not authenticated."
                });
        }

        CurrentUserDto response =
            new CurrentUserDto
            {
                UserId = userId,
                Email = User.FindFirstValue(ClaimTypes.Email),
                Role = User.FindFirstValue(ClaimTypes.Role),
                Name = User.FindFirstValue(ClaimTypes.Name)
            };

        return Ok(response);
    }

    /// <summary>
    /// Change user password
    /// </summary>
    /// <param name="request">Password change details</param>
    /// <returns>Password change result</returns>
    [HttpPut("change-password")]
    [Authorize]

    [ProducesResponseType(
    typeof(MessageResponseDto),
    StatusCodes.Status200OK)]
    [ProducesResponseType(
    typeof(ErrorResponseDto),
    StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
    typeof(ErrorResponseDto),
    StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ChangePassword(
        ChangePasswordDto request)
    {
        Claim? userIdClaim =
            User.FindFirst(ClaimTypes.NameIdentifier);

        if (userIdClaim == null ||
            !int.TryParse(userIdClaim.Value, out int userId))
        {
            return Unauthorized(
                new ErrorResponseDto
                {
                    Message = "User is not authenticated."
                });
        }

        string result =
            await _authService.ChangePasswordAsync(
                userId,
                request);

        return Ok(new MessageResponseDto
        {
            Message = result
        });
    }

    /// <summary>
    /// Generate OTP for password reset
    /// </summary>
    /// <param name="request">User email</param>
    /// <returns>Password reset OTP generation status</returns>
    [HttpPost("forgot-password")]
    [ProducesResponseType(
    typeof(SuccessResponseDto),
    StatusCodes.Status200OK)]
    [ProducesResponseType(
    typeof(ErrorResponseDto),
    StatusCodes.Status400BadRequest)]

    [ProducesResponseType(
    typeof(ErrorResponseDto),
    StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ForgotPassword(
    ForgotPasswordDto request)
    {
        _logger.LogInformation(
            "Forgot password request for {Email}",
            request.Email);

        string result =
            await _authService.ForgotPasswordAsync(
                request);

        return Ok(new SuccessResponseDto
        {
            Message = result
        });
    }

    /// <summary>
    /// Verify password reset OTP
    /// </summary>
    /// <param name="request">OTP verification details</param>
    /// <returns>OTP verification result</returns>
    [HttpPost("verify-otp")]
    [ProducesResponseType(
    typeof(MessageResponseDto),
    StatusCodes.Status200OK)]
    [ProducesResponseType(
    typeof(ErrorResponseDto),
    StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> VerifyOtp(
    VerifyOtpDto request)
    {
        _logger.LogInformation(
            "OTP verification request for {Email}",
            request.Email);

        string result =
            await _authService.VerifyOtpAsync(
                request);

        return Ok(new MessageResponseDto
        {
            Message = result
        });
    }

    /// <summary>
    /// Reset password using verified OTP
    /// </summary>
    /// <param name="request">Password reset details</param>
    /// <returns>Password reset result</returns>
    [HttpPost("reset-password")]
    [ProducesResponseType(
    typeof(MessageResponseDto),
    StatusCodes.Status200OK)]
    [ProducesResponseType(
    typeof(ErrorResponseDto),
    StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ResetPassword(
    ResetPasswordDto request)
    {
        _logger.LogInformation(
            "Password reset request for {Email}",
            request.Email);

        string result =
            await _authService.ResetPasswordAsync(
                request);

        return Ok(new MessageResponseDto
        {
            Message = result
        });
    }


}