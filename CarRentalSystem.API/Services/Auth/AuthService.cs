using AutoMapper;
using CarRentalSystem.Core.Common.Constants;
using CarRentalSystem.Core.Common.Exceptions;
using CarRentalSystem.Core.DTOs;
using CarRentalSystem.Core.Entities;
using CarRentalSystem.Core.Interfaces;
using Microsoft.Extensions.Logging;
using System.Security.Cryptography;
using System.Text;

namespace CarRentalSystem.API.Services.Auth;

/// <summary>
/// Handles authentication and account management operations.
/// </summary>
public class AuthService : IAuthService
{
    private readonly IRepositoryWrapper _repository;
    private readonly IJwtService _jwtService;
    private readonly ILogger<AuthService> _logger;
    private readonly IMapper _mapper;

    /// <summary>
    /// Initializes a new instance of AuthService.
    /// </summary>
    /// <param name="userRepository">User repository.</param>
    /// <param name="jwtService">JWT service.</param>
    /// <param name="logger">Logger instance.</param>
    /// <param name="otpRepository">OTP repository.</param>
    /// <param name="mapper">AutoMapper instance.</param>
    public AuthService(
    IRepositoryWrapper repository,
    IJwtService jwtService,
    ILogger<AuthService> logger,
    IMapper mapper)
    {
        _repository = repository;
        _jwtService = jwtService;
        _logger = logger;
        _mapper = mapper;
    }

    /// <summary>
    /// Registers a new user.
    /// </summary>
    /// <param name="request">Registration details.</param>
    /// <returns>Registered user information.</returns>

    public async Task<RegisterResponseDto> RegisterAsync(
    RegisterRequestDto request)
    {
        _logger.LogInformation(
            "Registration attempt for {Email}",
            request.Email);

        User? existingUser =
            await _repository.Users.GetByEmailAsync(
                request.Email);

        if (existingUser != null)
        {
            _logger.LogWarning(
                "Registration failed. Email already exists: {Email}",
                request.Email);

            throw new ConflictException(
                AuthMessages.EmailAlreadyExists);
        }

        User user =
            _mapper.Map<User>(request);

        user.Email =
            request.Email.Trim().ToLower();

        user.Role = Roles.Customer;

        await _repository.Users.AddAsync(user);

        (string Hash, string Salt) passwordData =
            CreatePasswordHash(request.Password);

        UserSecret userSecret =
            new UserSecret
            {
                UserId = user.Id,
                PasswordHash = passwordData.Hash,
                PasswordSalt = passwordData.Salt,
                FailedLoginAttempts = 0
            };

        await _repository.Users.AddUserSecretAsync(
            userSecret);

        await _repository.Users.SaveChangesAsync();

        _logger.LogInformation(
            "User registered successfully: {Email}",
            request.Email);

        RegisterResponseDto response =
            _mapper.Map<RegisterResponseDto>(user);

        response.Message =
            AuthMessages.UserRegisteredSuccessfully;

        return response;
    }

    /// <summary>
    /// Authenticates a user and generates a JWT token.
    /// </summary>
    /// <param name="request">Login credentials.</param>
    /// <returns>JWT token and user details.</returns>
    public async Task<LoginResponseDto> LoginAsync(
    LoginRequestDto request)
    {
        _logger.LogInformation(
            "Login attempt for {Email}",
            request.Email);

        User? user =
            await _repository.Users.GetByEmailAsync(
                request.Email.Trim().ToLower());

        _logger.LogInformation(
            "User Found: {Found}",
            user != null);

        if (user != null && !user.IsActive)
        {
            throw new UnauthorizedAccessException(
                AuthMessages.UserInactive);
        }

        if (user == null)
        {
            _logger.LogWarning(
                "Login failed for {Email}",
                request.Email);

            throw new UnauthorizedAccessException(
                AuthMessages.InvalidEmailOrPassword);
        }

        UserSecret? userSecret =
            await _repository.Users.GetUserSecretAsync(
                user.Id);

        _logger.LogInformation(
            "UserSecret Found: {Found}",
            userSecret != null);

        if (userSecret == null)
        {
            throw new UnauthorizedAccessException(
                AuthMessages.InvalidEmailOrPassword);
        }

        string computedHash =
            Convert.ToBase64String(
                SHA256.HashData(
                    Encoding.UTF8.GetBytes(
                        request.Password +
                        userSecret.PasswordSalt)));

        _logger.LogInformation(
            "Computed Hash: {ComputedHash}",
            computedHash);

        _logger.LogInformation(
            "Stored Hash: {StoredHash}",
            userSecret.PasswordHash);

        if (computedHash != userSecret.PasswordHash)
        {
            _logger.LogWarning(
                "Invalid password for {Email}",
                request.Email);

            throw new UnauthorizedAccessException(
                AuthMessages.InvalidEmailOrPassword);
        }

        string token =
            _jwtService.GenerateToken(user);

        _logger.LogInformation(
            "Login successful for {Email}",
            request.Email);

        LoginResponseDto response =
            _mapper.Map<LoginResponseDto>(user);

        response.Token = token;

        return response;
    }

    /// <summary>
    /// Changes the password for a user.
    /// </summary>
    /// <param name="userId">User identifier.</param>
    /// <param name="request">Password change details.</param>
    /// <returns>Operation result message.</returns>
    public async Task<string> ChangePasswordAsync(
    int userId,
    ChangePasswordDto request)
    {
        _logger.LogInformation(
            "Password change requested");

        UserSecret? userSecret =
            await _repository.Users.GetUserSecretAsync(
                userId);

        if (userSecret == null)
        {
            throw new NotFoundException(
                AuthMessages.UserNotFound);
        }

        string currentHash =
            Convert.ToBase64String(
                SHA256.HashData(
                    Encoding.UTF8.GetBytes(
                        request.CurrentPassword +
                        userSecret.PasswordSalt)));

        if (currentHash != userSecret.PasswordHash)
        {
            _logger.LogWarning(
                "Password change failed. Incorrect current password");

            throw new ConflictException(
                AuthMessages.CurrentPasswordIncorrect);
        }

        (string Hash, string Salt) newPasswordData =
            CreatePasswordHash(
                request.NewPassword);

        userSecret.PasswordHash =
            newPasswordData.Hash;

        userSecret.PasswordSalt =
            newPasswordData.Salt;

        await _repository.Users.UpdateUserSecretAsync(
            userSecret);

        await _repository.Users.SaveChangesAsync();

        _logger.LogInformation(
            "Password changed successfully for UserId {UserId}",
            userId);

        return AuthMessages.PasswordChangedSuccessfully;
    }

    /// <summary>
    /// Generates an OTP for password reset.
    /// </summary>
    /// <param name="request">User email details.</param>
    /// <returns>Operation result message.</returns>

    public async Task<string> ForgotPasswordAsync(
        ForgotPasswordDto request)
    {
        User? user =
            await _repository.Users.GetByEmailAsync(
                request.Email.Trim().ToLower());

        if (user == null)
        {
            _logger.LogWarning(
                "Forgot password requested for non-existing email {Email}",
                request.Email);

            throw new NotFoundException(
                AuthMessages.UserNotFound);
        }

        string otp =
            RandomNumberGenerator
                .GetInt32(100000, 999999)
                .ToString();

        PasswordResetOtp passwordOtp =
            new PasswordResetOtp
            {
                UserId = user.Id,
                OtpCode = otp,
                IsUsed = false,
                ExpiresAt =
                    DateTime.UtcNow.AddMinutes(10)
            };

        await _repository.OtpRepository.AddAsync(
            passwordOtp);

        await _repository.OtpRepository.SaveChangesAsync();

        _logger.LogInformation(
            "Password reset OTP generated for {Email}",
            request.Email);

        return AuthMessages.OtpGeneratedSuccessfully;
    }

    /// <summary>
    /// Verifies a password reset OTP.
    /// </summary>
    /// <param name="request">OTP verification details.</param>
    /// <returns>Operation result message.</returns>
    public async Task<string> VerifyOtpAsync(
    VerifyOtpDto request)
    {
        User? user =
            await _repository.Users.GetByEmailAsync(
                request.Email.Trim().ToLower());

        if (user == null)
        {
            throw new NotFoundException(
                AuthMessages.UserNotFound);
        }

        PasswordResetOtp? otp =
            await _repository.OtpRepository.GetByOtpAsync(
                user.Id,
                request.Otp);

        if (otp == null)
        {

            _logger.LogWarning(
                "Invalid OTP for {Email}",
                request.Email);

            throw new ConflictException(
                AuthMessages.InvalidOtp);
        }

        if (otp.IsUsed)
        {
            throw new ConflictException(
                AuthMessages.OtpAlreadyUsed);
        }

        if (otp.ExpiresAt < DateTime.UtcNow)
        {
            throw new ConflictException(
                AuthMessages.OtpExpired);
        }

        _logger.LogInformation(
            "OTP verified successfully for {Email}",
            request.Email);

        return AuthMessages.OtpVerifiedSuccessfully;
    }

    /// <summary>
    /// Resets the password using a verified OTP.
    /// </summary>
    /// <param name="request">Password reset details.</param>
    /// <returns>Operation result message.</returns>
    public async Task<string> ResetPasswordAsync(
    ResetPasswordDto request)
    {
        User? user =
            await _repository.Users.GetByEmailAsync(
                request.Email.Trim().ToLower());

        if (user == null)
        {
            throw new NotFoundException(
                AuthMessages.UserNotFound);
        }

        PasswordResetOtp? otp =
            await _repository.OtpRepository.GetByOtpAsync(
                user.Id,
                request.Otp);

        if (otp == null)
        {
            _logger.LogWarning(
                "Invalid OTP during password reset for {Email}",
                request.Email);

            throw new ConflictException(
                AuthMessages.InvalidOtp);
        }

        if (otp.IsUsed)
        {
            throw new ConflictException(
                AuthMessages.OtpAlreadyUsed);
        }

        if (otp.ExpiresAt < DateTime.UtcNow)
        {
            throw new ConflictException(
                AuthMessages.OtpExpired);
        }

        UserSecret? userSecret =
            await _repository.Users.GetUserSecretAsync(
                user.Id);

        if (userSecret == null)
        {
            throw new NotFoundException(
                AuthMessages.UserSecretNotFound);
        }

        (string Hash, string Salt) passwordData =
            CreatePasswordHash(
                request.NewPassword);

        userSecret.PasswordHash =
            passwordData.Hash;

        userSecret.PasswordSalt =
            passwordData.Salt;

        otp.IsUsed = true;

        await _repository.Users.UpdateUserSecretAsync(
            userSecret);

        await _repository.OtpRepository.SaveChangesAsync();

        await _repository.Users.SaveChangesAsync();

        _logger.LogInformation(
            "Password reset successfully for {Email}",
            request.Email);

        return AuthMessages.PasswordResetSuccessfully;
    }

    /// <summary>
    /// Creates a password hash and salt.
    /// </summary>
    /// <param name="password">Plain text password.</param>
    /// <returns>Password hash and salt.</returns>

    private static (string Hash, string Salt) CreatePasswordHash(string password)
    {
        string salt = Guid.NewGuid().ToString();

        using SHA256 sha256 = SHA256.Create();

        byte[] hashBytes =
            sha256.ComputeHash(
                Encoding.UTF8.GetBytes(password + salt));

        string hash =
            Convert.ToBase64String(hashBytes);

        return (hash, salt);

        
    }
}