using CarRentalSystem.Core.DTOs;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Xunit;

namespace CarRentalSystem.Tests.Integration;

/// <summary>
/// Integration tests for feedback endpoints.
/// </summary>

public class FeedbackIntegrationTests
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _httpClient;

    /// <summary>
    /// Initializes a new instance of the
    /// FeedbackIntegrationTests class.
    /// </summary>
    /// <param name="factory">
    /// Custom web application factory.
    /// </param>

    public FeedbackIntegrationTests(
        CustomWebApplicationFactory factory)
    {
        _httpClient = factory.CreateClient();
    }


    /// <summary>
    /// Verifies that creating feedback without
    /// authentication returns an unauthorized response.
    /// </summary>
    [Fact]
    public async Task CreateFeedback_WithoutToken_ShouldReturnUnauthorized()
    {
        _httpClient.DefaultRequestHeaders.Authorization = null;

        CreateFeedbackDto feedback =
            new CreateFeedbackDto
            {
                BookingId = 1,
                Rating = 5,
                Comment = "Excellent service"
            };

        HttpResponseMessage response =
            await _httpClient.PostAsJsonAsync(
                "/api/feedback",
                feedback);

        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode);
    }

    /// <summary>
    /// Verifies that feedback for a specific car
    /// can be retrieved successfully.
    /// </summary>

    [Fact]
    public async Task GetCarFeedbacks_ShouldReturnOk()
    {
        HttpResponseMessage response =
            await _httpClient.GetAsync(
                "/api/feedback/car/1");

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);
    }

    /// <summary>
    /// Verifies that a customer can create
    /// feedback successfully.
    /// </summary>
    [Fact]
    public async Task CreateFeedback_ShouldReturnCreated()
    {
        string email =
            Guid.NewGuid() + "@test.com";

        await _httpClient.PostAsJsonAsync(
            "/api/auth/register",
            new
            {
                FirstName = "Feedback",
                LastName = "User",
                Email = email,
                Password = "Password@123",
                PhoneNumber = "9876543210",
                Role = "Customer"
            });

        HttpResponseMessage loginResponse =
            await _httpClient.PostAsJsonAsync(
                "/api/auth/login",
                new
                {
                    Email = email,
                    Password = "Password@123"
                });

        LoginResponseDto? login =
            await loginResponse.Content
                .ReadFromJsonAsync<LoginResponseDto>();

        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(
                "Bearer",
                login!.Token);

        int offset =
            Random.Shared.Next(100, 1000);

        BookingDto booking =
            new BookingDto
            {
                CarId = 1,
                StartDate = DateTime.UtcNow.AddDays(offset),
                EndDate = DateTime.UtcNow.AddDays(offset + 2)
            };

        HttpResponseMessage bookingResponse =
            await _httpClient.PostAsJsonAsync(
                "/api/bookings",
                booking);

        Assert.Equal(
            HttpStatusCode.Created,
            bookingResponse.StatusCode);

        BookingResponseDto? createdBooking =
            await bookingResponse.Content
                .ReadFromJsonAsync<BookingResponseDto>();

        Assert.NotNull(createdBooking);

        await LoginAsAdmin();

        HttpResponseMessage approveResponse =
            await _httpClient.PutAsync(
                $"/api/bookings/{createdBooking.Id}/approve",
                null);

        Assert.Equal(
            HttpStatusCode.OK,
            approveResponse.StatusCode);

        HttpResponseMessage startResponse =
            await _httpClient.PutAsync(
                $"/api/bookings/{createdBooking.Id}/start-rental",
                null);

        Assert.Equal(
            HttpStatusCode.OK,
            startResponse.StatusCode);

        HttpResponseMessage returnResponse =
            await _httpClient.PutAsync(
                $"/api/bookings/{createdBooking.Id}/return-car",
                null);

        Assert.Equal(
            HttpStatusCode.OK,
            returnResponse.StatusCode);

        loginResponse =
            await _httpClient.PostAsJsonAsync(
                "/api/auth/login",
                new
                {
                    Email = email,
                    Password = "Password@123"
                });

        login =
            await loginResponse.Content
                .ReadFromJsonAsync<LoginResponseDto>();

        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(
                "Bearer",
                login!.Token);

        CreateFeedbackDto feedback =
            new CreateFeedbackDto
            {
                BookingId = createdBooking.Id,
                Rating = 5,
                Comment = "Excellent service"
            };

        HttpResponseMessage feedbackResponse =
            await _httpClient.PostAsJsonAsync(
                "/api/feedback",
                feedback);

        string feedbackBody =
            await feedbackResponse.Content
                .ReadAsStringAsync();

        Console.WriteLine(
            $"Feedback Status: {feedbackResponse.StatusCode}");

        Console.WriteLine(
            $"Feedback Response: {feedbackBody}");

        Assert.Equal(
            HttpStatusCode.Created,
            feedbackResponse.StatusCode);
    }

    /// <summary>
    /// Logs in using the seeded admin account.
    /// </summary>
    private async Task LoginAsAdmin()
    {
        HttpResponseMessage loginResponse =
            await _httpClient.PostAsJsonAsync(
                "/api/auth/login",
                new
                {
                    Email = "admin@test.com",
                    Password = "Password@123"
                });

        LoginResponseDto? login =
            await loginResponse.Content
                .ReadFromJsonAsync<LoginResponseDto>();

        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(
                "Bearer",
                login!.Token);
    }
}