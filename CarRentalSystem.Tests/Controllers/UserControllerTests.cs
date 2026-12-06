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

public class UsersControllerTests
{
    private readonly Mock<IUserService> _userServiceMock;
    private readonly Mock<ILogger<UsersController>> _loggerMock;
    private readonly UsersController _controller;

    public UsersControllerTests()
    {
        _userServiceMock = new Mock<IUserService>();
        _loggerMock = new Mock<ILogger<UsersController>>();

        _controller = new UsersController(
            _userServiceMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task GetUsers_ReturnsOk()
    {
        var users = new PagedResponseDto<UserDto>();

        _userServiceMock
            .Setup(x => x.GetAllAsync(null, 1, 10))
            .ReturnsAsync(users);

        var result =
            await _controller.GetUsers(null, 1, 10);

        var okResult =
            Assert.IsType<OkObjectResult>(result.Result);

        Assert.Equal(users, okResult.Value);
    }

    [Fact]
    public async Task GetUserById_ReturnsOk_WhenUserExists()
    {
        var user = new UserDto { Id = 1 };

        _userServiceMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(user);

        var result =
            await _controller.GetUserById(1);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task GetUserById_ReturnsNotFound_WhenUserMissing()
    {
        _userServiceMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync((UserDto?)null);

        var result =
            await _controller.GetUserById(1);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    private void SetUserClaims(
    string userId,
    string role)
    {
        var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, userId),
        new Claim(ClaimTypes.Role, role)
    };

        var identity =
            new ClaimsIdentity(claims);

        var principal =
            new ClaimsPrincipal(identity);

        _controller.ControllerContext =
            new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = principal
                }
            };
    }

    [Fact]
    public async Task UpdateUser_ReturnsOk()
    {
        SetUserClaims("1", "Customer");

        var dto = new UpdateUserDto();

        _userServiceMock
            .Setup(x => x.UpdateAsync(1, dto))
            .ReturnsAsync(true);

        var result =
            await _controller.UpdateUser(1, dto);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task UpdateUser_ReturnsUnauthorized_WhenTokenInvalid()
    {
        SetUserClaims("abc", "Customer");

        var dto = new UpdateUserDto();

        var result =
            await _controller.UpdateUser(1, dto);

        Assert.IsType<UnauthorizedObjectResult>(result);
    }

    [Fact]
    public async Task UpdateUser_ReturnsForbid_WhenCustomerUpdatesOtherUser()
    {
        SetUserClaims("1", "Customer");

        var dto = new UpdateUserDto();

        var result =
            await _controller.UpdateUser(2, dto);

        Assert.IsType<ForbidResult>(result);
    }

    [Fact]
    public async Task DeleteUser_ReturnsOk()
    {
        _userServiceMock
            .Setup(x => x.DeleteAsync(1))
            .ReturnsAsync(true);

        var result =
            await _controller.DeleteUser(1);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task DeleteUser_ReturnsNotFound()
    {
        _userServiceMock
            .Setup(x => x.DeleteAsync(1))
            .ReturnsAsync(false);

        var result =
            await _controller.DeleteUser(1);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task GetProfile_ReturnsUnauthorized_WhenNoClaims()
    {
        _controller.ControllerContext =
            new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };

        var result =
            await _controller.GetProfile();

        Assert.IsType<UnauthorizedObjectResult>(result);
    }

    [Fact]
    public async Task GetProfile_ReturnsOk_WhenUserExists()
    {
        SetUserClaims("1", "Customer");

        var profile = new UserProfileDto();

        _userServiceMock
            .Setup(x => x.GetProfileAsync(1))
            .ReturnsAsync(profile);

        var result =
            await _controller.GetProfile();

        Assert.IsType<OkObjectResult>(result);
    }

}