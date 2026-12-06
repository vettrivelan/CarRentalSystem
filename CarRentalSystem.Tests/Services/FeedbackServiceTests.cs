using AutoMapper;
using CarRentalSystem.API.Services.Feedbacks;
using CarRentalSystem.Core.Common.Exceptions;
using CarRentalSystem.Core.DTOs;
using CarRentalSystem.Core.Entities;
using CarRentalSystem.Core.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace CarRentalSystem.Tests.Services;

/// <summary>
/// Unit tests for FeedbackService business logic.
/// Verifies feedback creation, validation,
/// retrieval, and deletion operations.
/// </summary>

public class FeedbackServiceTests
{
    private readonly Mock<IFeedbackRepository> _feedbackRepositoryMock;
    private readonly Mock<IBookingRepository> _bookingRepositoryMock;
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<IRepositoryWrapper> _repositoryWrapperMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly Mock<ILogger<FeedbackService>> _loggerMock;
    private readonly FeedbackService _feedbackService;

    /// <summary>
    /// Initializes mocks and FeedbackService instance for testing.
    /// </summary>

    public FeedbackServiceTests()
    {
        _feedbackRepositoryMock =
            new Mock<IFeedbackRepository>();

        _bookingRepositoryMock =
            new Mock<IBookingRepository>();

        _userRepositoryMock =
            new Mock<IUserRepository>();

        _repositoryWrapperMock =
            new Mock<IRepositoryWrapper>();

        _mapperMock =
            new Mock<IMapper>();

        _loggerMock =
            new Mock<ILogger<FeedbackService>>();

        _repositoryWrapperMock
            .Setup(x => x.Feedbacks)
            .Returns(_feedbackRepositoryMock.Object);

        _repositoryWrapperMock
            .Setup(x => x.Bookings)
            .Returns(_bookingRepositoryMock.Object);

        _repositoryWrapperMock
            .Setup(x => x.Users)
            .Returns(_userRepositoryMock.Object);

        _feedbackService =
            new FeedbackService(
                _repositoryWrapperMock.Object,
                _mapperMock.Object,
                _loggerMock.Object);
    }

    /// <summary>
    /// Verifies that CreateFeedbackAsync creates feedback successfully
    /// when the booking is completed and valid data is provided.
    /// </summary>

    [Fact]
    public async Task CreateFeedbackAsync_ReturnsResponse_WhenBookingCompleted()
    {
        CreateFeedbackDto dto =
            new CreateFeedbackDto
            {
                BookingId = 1,
                Rating = 5,
                Comment = "Excellent"
            };

        Booking booking =
            new Booking
            {
                Id = 1,
                UserId = 1,
                CarId = 1,
                BookingStatus = "Completed"
            };

        User user =
            new User
            {
                FirstName = "John",
                LastName = "Doe"
            };

        _bookingRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(booking);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(user);

        FeedbackResponseDto result =
            await _feedbackService.CreateFeedbackAsync(dto);

        Assert.NotNull(result);

        _feedbackRepositoryMock.Verify(
            x => x.AddAsync(It.IsAny<Feedback>()),
            Times.Once);
    }

    /// <summary>
    /// Verifies that CreateFeedbackAsync throws BadRequestException
    /// when the rating value is outside the allowed range.
    /// </summary>

    [Fact]
    public async Task CreateFeedbackAsync_ThrowsBadRequest_WhenRatingInvalid()
    {
        CreateFeedbackDto dto =
            new CreateFeedbackDto
            {
                BookingId = 1,
                Rating = 10
            };

        await Assert.ThrowsAsync<BadRequestException>(
            () => _feedbackService.CreateFeedbackAsync(dto));
    }

    /// <summary>
    /// Verifies that CreateFeedbackAsync throws NotFoundException
    /// when the specified booking does not exist.
    /// </summary>

    [Fact]
    public async Task CreateFeedbackAsync_ThrowsNotFound_WhenBookingMissing()
    {
        CreateFeedbackDto dto =
            new CreateFeedbackDto
            {
                BookingId = 999,
                Rating = 5
            };

        _bookingRepositoryMock
            .Setup(x => x.GetByIdAsync(999))
            .ReturnsAsync((Booking?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _feedbackService.CreateFeedbackAsync(dto));
    }

    /// <summary>
    /// Verifies that CreateFeedbackAsync throws BadRequestException
    /// when feedback is submitted for a booking that is not completed.
    /// </summary>

    [Fact]
    public async Task CreateFeedbackAsync_ThrowsBadRequest_WhenBookingNotCompleted()
    {
        CreateFeedbackDto dto =
            new CreateFeedbackDto
            {
                BookingId = 1,
                Rating = 5
            };

        Booking booking =
            new Booking
            {
                Id = 1,
                BookingStatus = "Pending"
            };

        _bookingRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(booking);

        await Assert.ThrowsAsync<BadRequestException>(
            () => _feedbackService.CreateFeedbackAsync(dto));
    }

    /// <summary>
    /// Verifies that GetAllFeedbacksAsync returns
    /// all available feedback records.
    /// </summary>

    [Fact]
    public async Task GetAllFeedbacksAsync_ReturnsAllFeedbacks()
    {
        IEnumerable<Feedback> feedbacks =
        [
            new Feedback
        {
            Id = 1
        }
        ];

        IEnumerable<FeedbackResponseDto> response =
        [
            new FeedbackResponseDto
        {
            Id = 1
        }
        ];

        _feedbackRepositoryMock
            .Setup(x => x.GetAllAsync())
            .ReturnsAsync(feedbacks);

        _mapperMock
            .Setup(x => x.Map<IEnumerable<FeedbackResponseDto>>(feedbacks))
            .Returns(response);

        IEnumerable<FeedbackResponseDto> result =
            await _feedbackService.GetAllFeedbacksAsync();

        Assert.Single(result);
    }

    /// <summary>
    /// Verifies that DeleteFeedbackAsync deletes the feedback
    /// when the specified feedback exists.
    /// </summary>

    [Fact]
    public async Task DeleteFeedbackAsync_DeletesFeedback_WhenExists()
    {
        Feedback feedback =
            new Feedback
            {
                Id = 1
            };

        _feedbackRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(feedback);

        await _feedbackService.DeleteFeedbackAsync(1);

        _feedbackRepositoryMock.Verify(
            x => x.DeleteAsync(1),
            Times.Once);
    }

    /// <summary>
    /// Verifies that DeleteFeedbackAsync throws NotFoundException
    /// when the specified feedback does not exist.
    /// </summary>

    [Fact]
    public async Task DeleteFeedbackAsync_ThrowsNotFound_WhenFeedbackMissing()
    {
        _feedbackRepositoryMock
            .Setup(x => x.GetByIdAsync(999))
            .ReturnsAsync((Feedback?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _feedbackService.DeleteFeedbackAsync(999));
    }
}