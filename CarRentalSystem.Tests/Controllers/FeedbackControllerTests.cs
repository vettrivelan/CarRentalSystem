using CarRentalSystem.API.Controllers;
using CarRentalSystem.Core.DTOs;
using CarRentalSystem.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace CarRentalSystem.Tests.Controllers;

public class FeedbackControllerTests
{
    private readonly Mock<IFeedbackService>
        _feedbackServiceMock;

    private readonly Mock<ILogger<FeedbackController>>
        _loggerMock;

    private readonly FeedbackController
        _controller;

    public FeedbackControllerTests()
    {
        _feedbackServiceMock =
            new Mock<IFeedbackService>();

        _loggerMock =
            new Mock<ILogger<FeedbackController>>();

        _controller =
            new FeedbackController(
                _feedbackServiceMock.Object,
                _loggerMock.Object);
    }

    [Fact]
    public async Task CreateFeedback_ReturnsCreated()
    {
        CreateFeedbackDto dto =
            new CreateFeedbackDto();

        FeedbackResponseDto response =
            new FeedbackResponseDto();

        _feedbackServiceMock
            .Setup(x => x.CreateFeedbackAsync(dto))
            .ReturnsAsync(response);

        IActionResult result =
            await _controller.CreateFeedback(dto);

        ObjectResult createdResult =
            Assert.IsType<ObjectResult>(result);

        Assert.Equal(
            201,
            createdResult.StatusCode);
    }

    [Fact]
    public async Task GetCarFeedbacks_ReturnsOk()
    {
        List<FeedbackResponseDto> feedbacks =
            new List<FeedbackResponseDto>();

        _feedbackServiceMock
            .Setup(x => x.GetCarFeedbacksAsync(1))
            .ReturnsAsync(feedbacks);

        IActionResult result =
            await _controller.GetCarFeedbacks(1);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task GetAllFeedbacks_ReturnsOk()
    {
        List<FeedbackResponseDto> feedbacks =
            new List<FeedbackResponseDto>();

        _feedbackServiceMock
            .Setup(x => x.GetAllFeedbacksAsync())
            .ReturnsAsync(feedbacks);

        IActionResult result =
            await _controller.GetAllFeedbacks();

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task DeleteFeedback_ReturnsOk()
    {
        IActionResult result =
            await _controller.DeleteFeedback(1);

        Assert.IsType<OkObjectResult>(result);

        _feedbackServiceMock.Verify(
            x => x.DeleteFeedbackAsync(1),
            Times.Once);
    }
}