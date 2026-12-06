using AutoMapper;
using CarRentalSystem.API.Services.Auth;
using CarRentalSystem.Core.Common.Exceptions;
using CarRentalSystem.Core.DTOs;
using CarRentalSystem.Core.Entities;
using CarRentalSystem.Core.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;
using System.Security.Cryptography;
using System.Text;
using Xunit;

namespace CarRentalSystem.Tests.Services;

/// <summary>
/// Unit tests for AuthService business logic.
/// Verifies registration, login, password management,
/// OTP validation, and password reset functionality.
/// </summary>
public class AuthServiceTests
{

    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<IRepositoryWrapper> _repositoryWrapperMock;
    private readonly Mock<IJwtService> _jwtServiceMock;
    private readonly Mock<ILogger<AuthService>> _loggerMock;
    private readonly Mock<IPasswordResetOtpRepository> _otpRepositoryMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly AuthService _authService;

    /// <summary>
    /// Initializes mocks and AuthService instance for testing.
    /// </summary>

    public AuthServiceTests()
    {

        _repositoryWrapperMock =
            new Mock<IRepositoryWrapper>();

        _userRepositoryMock =
            new Mock<IUserRepository>();

        _jwtServiceMock =
            new Mock<IJwtService>();

        _loggerMock =
            new Mock<ILogger<AuthService>>();

        _otpRepositoryMock =
            new Mock<IPasswordResetOtpRepository>();

        _mapperMock =
            new Mock<IMapper>();

        _repositoryWrapperMock
            .Setup(x => x.Users)
            .Returns(_userRepositoryMock.Object);

        _repositoryWrapperMock
            .Setup(x => x.OtpRepository)
            .Returns(_otpRepositoryMock.Object);

        _authService =
            new AuthService(
                _repositoryWrapperMock.Object,
                _jwtServiceMock.Object,
                _loggerMock.Object,
                _mapperMock.Object);
    }

    /// <summary>
    /// Verifies that RegisterAsync creates a new user
    /// and returns a response when the email does not exist.
    /// </summary>

    [Fact]
    public async Task RegisterAsync_ReturnsResponse_WhenUserDoesNotExist()
    {
        RegisterRequestDto request =
            new RegisterRequestDto
            {
                Email = "test@test.com",
                Password = "Password123"
            };

        User user =
            new User
            {
                Id = 1,
                Email = request.Email
            };

        RegisterResponseDto response =
            new RegisterResponseDto
            {
                UserId = 1,
                Email = request.Email
            };

        _userRepositoryMock
            .Setup(x => x.GetByEmailAsync(request.Email))
            .ReturnsAsync((User?)null);

        _mapperMock
            .Setup(x => x.Map<User>(request))
            .Returns(user);

        _mapperMock
            .Setup(x => x.Map<RegisterResponseDto>(user))
            .Returns(response);

        RegisterResponseDto result =
            await _authService.RegisterAsync(request);

        Assert.NotNull(result);

        _userRepositoryMock.Verify(
            x => x.AddAsync(It.IsAny<User>()),
            Times.Once);
    }

    /// <summary>
    /// Verifies that RegisterAsync throws ConflictException
    /// when a user with the same email already exists.
    /// </summary>

    [Fact]
    public async Task RegisterAsync_ThrowsConflictException_WhenEmailExists()
    {
        RegisterRequestDto request =
            new RegisterRequestDto
            {
                Email = "test@test.com"
            };

        _userRepositoryMock
            .Setup(x => x.GetByEmailAsync(request.Email))
            .ReturnsAsync(new User());

        await Assert.ThrowsAsync<ConflictException>(
            () => _authService.RegisterAsync(request));
    }

    /// <summary>
    /// Verifies that LoginAsync returns a JWT token
    /// when valid credentials are provided.
    /// </summary>

    [Fact]
    public async Task LoginAsync_ReturnsToken_WhenCredentialsAreValid()
    {
        string salt = "abc";

        string hash =
            Convert.ToBase64String(
                SHA256.HashData(
                    Encoding.UTF8.GetBytes(
                        "Password123" + salt)));

        User user =
            new User
            {
                Id = 1,
                Email = "test@test.com",
                IsActive = true
            };

        UserSecret secret =
            new UserSecret
            {
                PasswordHash = hash,
                PasswordSalt = salt
            };

        LoginRequestDto request =
            new LoginRequestDto
            {
                Email = user.Email,
                Password = "Password123"
            };

        LoginResponseDto response =
            new LoginResponseDto();

        _userRepositoryMock
            .Setup(x => x.GetByEmailAsync(It.IsAny<string>()))
            .ReturnsAsync(user);

        _userRepositoryMock
            .Setup(x => x.GetUserSecretAsync(user.Id))
            .ReturnsAsync(secret);

        _jwtServiceMock
            .Setup(x => x.GenerateToken(user))
            .Returns("token");

        _mapperMock
            .Setup(x => x.Map<LoginResponseDto>(user))
            .Returns(response);

        LoginResponseDto result =
            await _authService.LoginAsync(request);

        Assert.Equal("token", result.Token);
    }

    /// <summary>
    /// Verifies that LoginAsync throws UnauthorizedAccessException
    /// when the provided password is invalid.
    /// </summary>

    [Fact]
    public async Task LoginAsync_ThrowsUnauthorized_WhenPasswordInvalid()
    {
        User user =
            new User
            {
                Id = 1,
                Email = "test@test.com",
                IsActive = true
            };

        UserSecret secret =
            new UserSecret
            {
                PasswordHash = "wronghash",
                PasswordSalt = "salt"
            };

        _userRepositoryMock
            .Setup(x => x.GetByEmailAsync(It.IsAny<string>()))
            .ReturnsAsync(user);

        _userRepositoryMock
            .Setup(x => x.GetUserSecretAsync(user.Id))
            .ReturnsAsync(secret);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => _authService.LoginAsync(
                new LoginRequestDto
                {
                    Email = user.Email,
                    Password = "123"
                }));
    }

    /// <summary>
    /// Verifies that ChangePasswordAsync updates the password
    /// successfully when the current password is valid.
    /// </summary>

    [Fact]
    public async Task ChangePasswordAsync_ReturnsSuccess_WhenCurrentPasswordValid()
    {
        string salt = "abc";

        string hash =
            Convert.ToBase64String(
                SHA256.HashData(
                    Encoding.UTF8.GetBytes(
                        "OldPassword" + salt)));

        UserSecret secret =
            new UserSecret
            {
                UserId = 1,
                PasswordHash = hash,
                PasswordSalt = salt
            };

        _userRepositoryMock
            .Setup(x => x.GetUserSecretAsync(1))
            .ReturnsAsync(secret);

        string result =
            await _authService.ChangePasswordAsync(
                1,
                new ChangePasswordDto
                {
                    CurrentPassword = "OldPassword",
                    NewPassword = "NewPassword"
                });

        Assert.NotNull(result);
    }

    /// <summary>
    /// Verifies that ForgotPasswordAsync generates and stores
    /// an OTP when the user exists.
    /// </summary>

    [Fact]
    public async Task ForgotPasswordAsync_ReturnsSuccess_WhenUserExists()
    {
        User user =
            new User
            {
                Id = 1,
                Email = "test@test.com"
            };

        _userRepositoryMock
            .Setup(x => x.GetByEmailAsync(It.IsAny<string>()))
            .ReturnsAsync(user);

        string result =
            await _authService.ForgotPasswordAsync(
                new ForgotPasswordDto
                {
                    Email = user.Email
                });

        Assert.NotNull(result);

        _otpRepositoryMock.Verify(
            x => x.AddAsync(It.IsAny<PasswordResetOtp>()),
            Times.Once);
    }

    /// <summary>
    /// Verifies that VerifyOtpAsync returns success
    /// when a valid and unexpired OTP is provided.
    /// </summary>

    [Fact]
    public async Task VerifyOtpAsync_ReturnsSuccess_WhenOtpValid()
    {
        User user =
            new User
            {
                Id = 1,
                Email = "test@test.com"
            };

        PasswordResetOtp otp =
            new PasswordResetOtp
            {
                UserId = 1,
                OtpCode = "123456",
                IsUsed = false,
                ExpiresAt = DateTime.UtcNow.AddMinutes(5)
            };

        _userRepositoryMock
            .Setup(x => x.GetByEmailAsync(It.IsAny<string>()))
            .ReturnsAsync(user);

        _otpRepositoryMock
            .Setup(x => x.GetByOtpAsync(1, "123456"))
            .ReturnsAsync(otp);

        string result =
            await _authService.VerifyOtpAsync(
                new VerifyOtpDto
                {
                    Email = user.Email,
                    Otp = "123456"
                });

        Assert.NotNull(result);
    }

    /// <summary>
    /// Verifies that ResetPasswordAsync updates the user's password
    /// when a valid OTP is provided.
    /// </summary>

    [Fact]
    public async Task ResetPasswordAsync_ReturnsSuccess_WhenOtpValid()
    {
        User user =
            new User
            {
                Id = 1,
                Email = "test@test.com"
            };

        UserSecret secret =
            new UserSecret
            {
                UserId = 1
            };

        PasswordResetOtp otp =
            new PasswordResetOtp
            {
                UserId = 1,
                OtpCode = "123456",
                IsUsed = false,
                ExpiresAt = DateTime.UtcNow.AddMinutes(5)
            };

        _userRepositoryMock
            .Setup(x => x.GetByEmailAsync(It.IsAny<string>()))
            .ReturnsAsync(user);

        _userRepositoryMock
            .Setup(x => x.GetUserSecretAsync(1))
            .ReturnsAsync(secret);

        _otpRepositoryMock
            .Setup(x => x.GetByOtpAsync(1, "123456"))
            .ReturnsAsync(otp);

        string result =
            await _authService.ResetPasswordAsync(
                new ResetPasswordDto
                {
                    Email = user.Email,
                    Otp = "123456",
                    NewPassword = "Password123"
                });

        Assert.NotNull(result);
    }
}


