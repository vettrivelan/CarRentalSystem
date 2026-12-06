using CarRentalSystem.API.Controllers;
using CarRentalSystem.Core.DTOs;
using CarRentalSystem.Core.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using System.Security.Claims;
using Xunit;

namespace CarRentalSystem.Tests.Controllers;

/// <summary>
/// Unit tests for AuthController.
/// Verifies authentication related endpoints and responses.
/// </summary>

public class AuthControllerTests
{
    private readonly Mock<IAuthService> _authServiceMock;
    private readonly Mock<ILogger<AuthController>> _loggerMock;
    private readonly AuthController _controller;

    /// <summary>
    /// Initializes test dependencies and controller instance.
    /// </summary>

    public AuthControllerTests()
    {
        _authServiceMock =
            new Mock<IAuthService>();

        _loggerMock =
            new Mock<ILogger<AuthController>>();

        _controller =
            new AuthController(
                _authServiceMock.Object,
                _loggerMock.Object);
    }

    /// <summary>
    /// Sets mock user claims in HttpContext for authenticated requests.
    /// </summary>
    /// <param name="userId">User identifier.</param>
    /// <param name="email">User email.</param>
    /// <param name="role">User role.</param>
    /// <param name="name">User name.</param>
    private void SetUserClaims(
        string userId,
        string email = "test@test.com",
        string role = "Customer",
        string name = "John")
    {
        var claims = new List<Claim>
        {
            new Claim(
                ClaimTypes.NameIdentifier,
                userId),

            new Claim(
                ClaimTypes.Email,
                email),

            new Claim(
                ClaimTypes.Role,
                role),

            new Claim(
                ClaimTypes.Name,
                name)
        };

        var identity =
            new ClaimsIdentity(claims);

        var principal =
            new ClaimsPrincipal(identity);

        _controller.ControllerContext =
            new ControllerContext
            {
                HttpContext =
                    new DefaultHttpContext
                    {
                        User = principal
                    }
            };
    }

    /// <summary>
    /// Verifies that Register returns 201 Created when registration succeeds.
    /// </summary>
    [Fact]
    public async Task Register_ReturnsCreated()
    {
        var request =
            new RegisterRequestDto();

        _authServiceMock
            .Setup(x => x.RegisterAsync(request))
            .ReturnsAsync(
                new RegisterResponseDto());

        var result =
            await _controller.Register(request);

        var createdResult =
            Assert.IsType<ObjectResult>(result);

        Assert.Equal(
            StatusCodes.Status201Created,
            createdResult.StatusCode);
    }

    /// <summary>
    /// Verifies that Login returns 200 OK when credentials are valid.
    /// </summary>

    [Fact]
    public async Task Login_ReturnsOk()
    {
        var request =
            new LoginRequestDto();

        _authServiceMock
            .Setup(x => x.LoginAsync(request))
            .ReturnsAsync(
                new LoginResponseDto());

        var result =
            await _controller.Login(request);

        Assert.IsType<OkObjectResult>(result);
    }

    /// <summary>
    /// Verifies that Me returns 401 Unauthorized when no authenticated user exists.
    /// </summary>

    [Fact]
    public void Me_ReturnsUnauthorized_WhenUserMissing()
    {
        _controller.ControllerContext =
            new ControllerContext
            {
                HttpContext =
                    new DefaultHttpContext()
            };

        var result =
            _controller.Me();

        Assert.IsType<UnauthorizedObjectResult>(
            result);
    }

    /// <summary>
    /// Verifies that Me returns 401 Unauthorized when user id claim is invalid.
    /// </summary>

    [Fact]
    public void Me_ReturnsUnauthorized_WhenUserIdInvalid()
    {
        SetUserClaims("abc");

        var result =
            _controller.Me();

        Assert.IsType<UnauthorizedObjectResult>(
            result);
    }

    /// <summary>
    /// Verifies that Me returns 200 OK when authenticated user exists.
    /// </summary>

    [Fact]
    public void Me_ReturnsOk_WhenUserExists()
    {
        SetUserClaims("1");

        var result =
            _controller.Me();

        Assert.IsType<OkObjectResult>(
            result);
    }

    /// <summary>
    /// Verifies that ChangePassword returns 401 Unauthorized when user is not authenticated.
    /// </summary>

    [Fact]
    public async Task ChangePassword_ReturnsUnauthorized_WhenUserMissing()
    {
        _controller.ControllerContext =
            new ControllerContext
            {
                HttpContext =
                    new DefaultHttpContext()
            };

        var request =
            new ChangePasswordDto();

        var result =
            await _controller.ChangePassword(
                request);

        Assert.IsType<UnauthorizedObjectResult>(
            result);
    }

    /// <summary>
    /// Verifies that ChangePassword returns 401 Unauthorized when user id claim is invalid.
    /// </summary>

    [Fact]
    public async Task ChangePassword_ReturnsUnauthorized_WhenUserIdInvalid()
    {
        SetUserClaims("abc");

        var request =
            new ChangePasswordDto();

        var result =
            await _controller.ChangePassword(
                request);

        Assert.IsType<UnauthorizedObjectResult>(
            result);
    }

    /// <summary>
    /// Verifies that ChangePassword returns 200 OK when password is changed successfully.
    /// </summary>

    [Fact]
    public async Task ChangePassword_ReturnsOk()
    {
        SetUserClaims("1");

        var request =
            new ChangePasswordDto();

        _authServiceMock
            .Setup(x =>
                x.ChangePasswordAsync(
                    1,
                    request))
            .ReturnsAsync(
                "Password changed successfully");

        var result =
            await _controller.ChangePassword(
                request);

        Assert.IsType<OkObjectResult>(
            result);
    }

    /// <summary>
    /// Verifies that ForgotPassword returns 200 OK when OTP is sent successfully.
    /// </summary>

    [Fact]
    public async Task ForgotPassword_ReturnsOk()
    {
        var request =
            new ForgotPasswordDto();

        _authServiceMock
            .Setup(x =>
                x.ForgotPasswordAsync(
                    request))
            .ReturnsAsync(
                "OTP sent");

        var result =
            await _controller.ForgotPassword(
                request);

        Assert.IsType<OkObjectResult>(
            result);
    }

    /// <summary>
    /// Verifies that VerifyOtp returns 200 OK when OTP validation succeeds.
    /// </summary>

    [Fact]
    public async Task VerifyOtp_ReturnsOk()
    {
        var request =
            new VerifyOtpDto();

        _authServiceMock
            .Setup(x =>
                x.VerifyOtpAsync(
                    request))
            .ReturnsAsync(
                "OTP verified");

        var result =
            await _controller.VerifyOtp(
                request);

        Assert.IsType<OkObjectResult>(
            result);
    }

    /// <summary>
    /// Verifies that ResetPassword returns 200 OK when password reset succeeds.
    /// </summary>

    [Fact]
    public async Task ResetPassword_ReturnsOk()
    {
        var request =
            new ResetPasswordDto();

        _authServiceMock
            .Setup(x =>
                x.ResetPasswordAsync(
                    request))
            .ReturnsAsync(
                "Password reset");

        var result =
            await _controller.ResetPassword(
                request);

        Assert.IsType<OkObjectResult>(
            result);
    }
}