using CarRentalSystem.Core.DTOs;

namespace CarRentalSystem.Core.Interfaces;

/// <summary>
/// Provides authentication and account management operations.
/// </summary>
public interface IAuthService
{
    /// <summary>
    /// Registers a new user.
    /// </summary>
    /// <param name="request">Registration details.</param>
    /// <returns>Registered user information.</returns>
    Task<RegisterResponseDto> RegisterAsync(
        RegisterRequestDto request);

    /// <summary>
    /// Authenticates a user.
    /// </summary>
    /// <param name="request">Login credentials.</param>
    /// <returns>JWT token and user details.</returns>
    Task<LoginResponseDto> LoginAsync(
        LoginRequestDto request);

    /// <summary>
    /// Changes the password for a user.
    /// </summary>
    /// <param name="userId">User identifier.</param>
    /// <param name="request">Password change details.</param>
    /// <returns>Operation result message.</returns>
    Task<string> ChangePasswordAsync(
        int userId,
        ChangePasswordDto request);

    /// <summary>
    /// Generates an OTP for password reset.
    /// </summary>
    /// <param name="request">User email details.</param>
    /// <returns>Operation result message.</returns>
    Task<string> ForgotPasswordAsync(
        ForgotPasswordDto request);

    /// <summary>
    /// Verifies a password reset OTP.
    /// </summary>
    /// <param name="request">OTP verification details.</param>
    /// <returns>Operation result message.</returns>
    Task<string> VerifyOtpAsync(
        VerifyOtpDto request);

    /// <summary>
    /// Resets the password using a verified OTP.
    /// </summary>
    /// <param name="request">Password reset details.</param>
    /// <returns>Operation result message.</returns>
    Task<string> ResetPasswordAsync(
        ResetPasswordDto request);
}