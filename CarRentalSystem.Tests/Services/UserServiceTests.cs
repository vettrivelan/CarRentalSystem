using AutoMapper;
using CarRentalSystem.API.Services.Users;
using CarRentalSystem.Core.DTOs;
using CarRentalSystem.Core.Entities;
using CarRentalSystem.Core.Interfaces;
using Moq;
using Xunit;
using Microsoft.Extensions.Logging;

namespace CarRentalSystem.Tests.Services;

/// <summary>
/// Unit tests for UserService business logic.
/// Verifies user retrieval, profile retrieval,
/// update, and delete operations.
/// </summary>

public class UserServiceTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly UserService _userService;
    private readonly Mock<ILogger<UserService>>
    _loggerMock;

    /// <summary>
    /// Initializes mocks and UserService instance
    /// required for unit testing.
    /// </summary>
    public UserServiceTests()
    {
        _userRepositoryMock =
            new Mock<IUserRepository>();

        _mapperMock =
            new Mock<IMapper>();

        _loggerMock =
            new Mock<ILogger<UserService>>();

        _userService =
            new UserService(
                _userRepositoryMock.Object,
                _mapperMock.Object,
                _loggerMock.Object);
    }

    /// <summary>
    /// Verifies that GetByIdAsync returns user details
    /// when the specified user exists.
    /// </summary>

    [Fact]
    public async Task GetByIdAsync_ReturnsUser_WhenUserExists()
    {
        User user =
            new User
            {
                Id = 1,
                FirstName = "John"
            };

        UserDto dto =
            new UserDto
            {
                Id = 1,
                FirstName = "John"
            };

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(user);

        _mapperMock
            .Setup(x => x.Map<UserDto>(user))
            .Returns(dto);

        UserDto? result =
            await _userService.GetByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
    }

    /// <summary>
    /// Verifies that GetByIdAsync returns null
    /// when the specified user does not exist.
    /// </summary>

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenUserNotFound()
    {
        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(999))
            .ReturnsAsync((User?)null);

        UserDto? result =
            await _userService.GetByIdAsync(999);

        Assert.Null(result);
    }

    /// <summary>
    /// Verifies that GetProfileAsync returns
    /// user profile information when the user exists.
    /// </summary>

    [Fact]
    public async Task GetProfileAsync_ReturnsProfile_WhenUserExists()
    {
        User user =
            new User
            {
                Id = 1
            };

        UserProfileDto profile =
            new UserProfileDto
            {
                Id = 1
            };

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(user);

        _mapperMock
            .Setup(x => x.Map<UserProfileDto>(user))
            .Returns(profile);

        UserProfileDto? result =
            await _userService.GetProfileAsync(1);

        Assert.NotNull(result);
    }

    /// <summary>
    /// Verifies that UpdateAsync successfully updates
    /// an existing user and returns true.
    /// </summary>

    [Fact]
    public async Task UpdateAsync_ReturnsTrue_WhenUserExists()
    {
        User user =
            new User
            {
                Id = 1
            };

        UpdateUserDto dto =
            new UpdateUserDto
            {
                FirstName = "Updated"
            };

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(user);

        bool result =
            await _userService.UpdateAsync(1, dto);

        Assert.True(result);

        _userRepositoryMock.Verify(
            x => x.UpdateAsync(It.IsAny<User>()),
            Times.Once);
    }

    /// <summary>
    /// Verifies that UpdateAsync returns false
    /// when the specified user does not exist.
    /// </summary>

    [Fact]
    public async Task UpdateAsync_ReturnsFalse_WhenUserNotFound()
    {
        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(999))
            .ReturnsAsync((User?)null);

        bool result =
            await _userService.UpdateAsync(
                999,
                new UpdateUserDto());

        Assert.False(result);
    }

    /// <summary>
    /// Verifies that DeleteAsync successfully deletes
    /// an existing user and returns true.
    /// </summary>

    [Fact]
    public async Task DeleteAsync_ReturnsTrue_WhenUserExists()
    {
        User user =
            new User
            {
                Id = 1
            };

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(user);

        bool result =
            await _userService.DeleteAsync(1);

        Assert.True(result);

        _userRepositoryMock.Verify(
            x => x.DeleteAsync(1),
            Times.Once);
    }

    /// <summary>
    /// Verifies that DeleteAsync returns false
    /// when the specified user does not exist.
    /// </summary>

    [Fact]
    public async Task DeleteAsync_ReturnsFalse_WhenUserNotFound()
    {
        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(999))
            .ReturnsAsync((User?)null);

        bool result =
            await _userService.DeleteAsync(999);

        Assert.False(result);
    }

}