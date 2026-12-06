using CarRentalSystem.API.Controllers;
using CarRentalSystem.API.Services.Bookings;
using CarRentalSystem.Core.DTOs;
using CarRentalSystem.Core.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using System.Security.Claims;
using Xunit;

namespace CarRentalSystem.Tests.Controllers;

public class BookingControllerTests
{
    private readonly Mock<IBookingService> _bookingServiceMock;
    private readonly Mock<ILogger<BookingController>> _loggerMock;
    private readonly BookingController _controller;

    public BookingControllerTests()
    {
        _bookingServiceMock =
            new Mock<IBookingService>();

        _loggerMock =
            new Mock<ILogger<BookingController>>();

        _controller =
            new BookingController(
                _bookingServiceMock.Object,
                _loggerMock.Object);
    }

    private void SetUserClaims(string userId)
    {
        var claims = new List<Claim>
        {
            new Claim(
                ClaimTypes.NameIdentifier,
                userId)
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

    [Fact]
    public async Task GetAllBookings_ReturnsOk()
    {
        var bookings =
            new List<BookingSummaryDto>();

        _bookingServiceMock
            .Setup(x => x.GetAllBookingsAsync())
            .ReturnsAsync(bookings);

        var result =
            await _controller.GetAllBookings();

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task GetBookingById_ReturnsOk()
    {
        var booking =
            new BookingDetailDto();

        _bookingServiceMock
            .Setup(x => x.GetBookingByIdAsync(1))
            .ReturnsAsync(booking);

        var result =
            await _controller.GetBookingById(1);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task GetMyBookings_ReturnsUnauthorized()
    {
        SetUserClaims("abc");

        var result =
            await _controller.GetMyBookings();

        Assert.IsType<UnauthorizedObjectResult>(
            result);
    }

    [Fact]
    public async Task GetMyBookings_ReturnsOk()
    {
        SetUserClaims("1");

        _bookingServiceMock
            .Setup(x => x.GetMyBookingsAsync(1))
            .ReturnsAsync(
                new List<MyBookingDto>());

        var result =
            await _controller.GetMyBookings();

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task AddBooking_ReturnsUnauthorized()
    {
        SetUserClaims("abc");

        var dto =
            new BookingDto();

        var result =
            await _controller.AddBooking(dto);

        Assert.IsType<UnauthorizedObjectResult>(
            result);
    }

    [Fact]
    public async Task AddBooking_ReturnsCreated()
    {
        SetUserClaims("1");

        var dto =
            new BookingDto();

        _bookingServiceMock
            .Setup(x =>
                x.AddBookingAsync(dto, 1))
            .ReturnsAsync(
                new BookingResponseDto());

        var result =
            await _controller.AddBooking(dto);

        var createdResult =
            Assert.IsType<ObjectResult>(result);

        Assert.Equal(
            StatusCodes.Status201Created,
            createdResult.StatusCode);
    }

    [Fact]
    public async Task UpdateBooking_ReturnsOk()
    {
        var dto =
            new BookingUpdateDto();

        var result =
            await _controller.UpdateBooking(
                1,
                dto);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task DeleteBooking_ReturnsOk()
    {
        var result =
            await _controller.DeleteBooking(1);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task ApproveBooking_ReturnsOk()
    {
        var result =
            await _controller.ApproveBooking(1);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task RejectBooking_ReturnsOk()
    {
        var result =
            await _controller.RejectBooking(1);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task StartRental_ReturnsOk()
    {
        var result =
            await _controller.StartRental(1);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task ReturnCar_ReturnsOk()
    {
        var result =
            await _controller.ReturnCar(1);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task CalculateCost_ReturnsOk()
    {
        var dto =
            new CalculateCostDto();

        _bookingServiceMock
            .Setup(x => x.CalculateCostAsync(dto))
            .ReturnsAsync(
                new CalculateCostResponseDto());

        var result =
            await _controller.CalculateCost(dto);

        Assert.IsType<OkObjectResult>(result);
    }
}