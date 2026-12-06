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

public class PaymentsControllerTests
{
    private readonly Mock<IPaymentService> _paymentServiceMock;
    private readonly Mock<ILogger<PaymentsController>> _loggerMock;
    private readonly PaymentsController _controller;

    public PaymentsControllerTests()
    {
        _paymentServiceMock =
            new Mock<IPaymentService>();

        _loggerMock =
            new Mock<ILogger<PaymentsController>>();

        _controller =
            new PaymentsController(
                _paymentServiceMock.Object,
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
    public async Task GetAllPayments_ReturnsOk()
    {
        // Arrange
        var payments =
            new List<PaymentResponseDto>();

        _paymentServiceMock
            .Setup(x => x.GetAllPaymentsAsync())
            .ReturnsAsync(payments);

        // Act
        var result =
            await _controller.GetAllPayments();

        // Assert
        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task GetPaymentById_ReturnsOk_WhenPaymentExists()
    {
        // Arrange
        var payment =
            new PaymentResponseDto();

        _paymentServiceMock
            .Setup(x => x.GetPaymentByIdAsync(1))
            .ReturnsAsync(payment);

        // Act
        var result =
            await _controller.GetPaymentById(1);

        // Assert
        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task GetPaymentById_ReturnsNotFound_WhenPaymentMissing()
    {
        // Arrange
        _paymentServiceMock
            .Setup(x => x.GetPaymentByIdAsync(1))
            .ReturnsAsync((PaymentResponseDto?)null);

        // Act
        var result =
            await _controller.GetPaymentById(1);

        // Assert
        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task CreatePayment_ReturnsCreated()
    {
        // Arrange
        var dto =
            new CreatePaymentDto();

        var response =
            new PaymentResponseDto
            {
                PaymentId = 1
            };

        _paymentServiceMock
            .Setup(x => x.CreatePaymentAsync(dto))
            .ReturnsAsync(response);

        // Act
        var result =
            await _controller.CreatePayment(dto);

        // Assert
        Assert.IsType<CreatedAtActionResult>(result);
    }

    [Fact]
    public async Task GetPaymentByBookingId_ReturnsOk()
    {
        // Arrange
        var payment =
            new PaymentResponseDto();

        _paymentServiceMock
            .Setup(x =>
                x.GetPaymentByBookingIdAsync(1))
            .ReturnsAsync(payment);

        // Act
        var result =
            await _controller.GetPaymentByBookingId(1);

        // Assert
        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task GetPaymentByBookingId_ReturnsNotFound()
    {
        // Arrange
        _paymentServiceMock
            .Setup(x =>
                x.GetPaymentByBookingIdAsync(1))
            .ReturnsAsync((PaymentResponseDto?)null);

        // Act
        var result =
            await _controller.GetPaymentByBookingId(1);

        // Assert
        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task GetMyPayments_ReturnsUnauthorized_WhenClaimMissing()
    {
        // Arrange
        _controller.ControllerContext =
            new ControllerContext
            {
                HttpContext =
                    new DefaultHttpContext()
            };

        // Act
        var result =
            await _controller.GetMyPayments();

        // Assert
        Assert.IsType<UnauthorizedObjectResult>(result);
    }

    [Fact]
    public async Task GetMyPayments_ReturnsUnauthorized_WhenClaimInvalid()
    {
        // Arrange
        SetUserClaims("abc");

        // Act
        var result =
            await _controller.GetMyPayments();

        // Assert
        Assert.IsType<UnauthorizedObjectResult>(result);
    }

    [Fact]
    public async Task GetMyPayments_ReturnsOk()
    {
        // Arrange
        SetUserClaims("1");

        _paymentServiceMock
            .Setup(x => x.GetMyPaymentsAsync(1))
            .ReturnsAsync(
                new List<PaymentResponseDto>());

        // Act
        var result =
            await _controller.GetMyPayments();

        // Assert
        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task DeletePayment_ReturnsOk_WhenDeleted()
    {
        // Arrange
        _paymentServiceMock
            .Setup(x => x.DeletePaymentAsync(1))
            .ReturnsAsync(true);

        // Act
        var result =
            await _controller.DeletePayment(1);

        // Assert
        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task DeletePayment_ReturnsNotFound_WhenPaymentMissing()
    {
        // Arrange
        _paymentServiceMock
            .Setup(x => x.DeletePaymentAsync(1))
            .ReturnsAsync(false);

        // Act
        var result =
            await _controller.DeletePayment(1);

        // Assert
        Assert.IsType<NotFoundObjectResult>(result);
    }
}