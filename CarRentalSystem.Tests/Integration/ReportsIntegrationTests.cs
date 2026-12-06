using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using CarRentalSystem.Core.DTOs;
using Xunit;

namespace CarRentalSystem.Tests.Integration;

/// <summary>
/// Integration tests for report endpoints.
/// </summary>

public class ReportsIntegrationTests
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _httpClient;

    /// <summary>
    /// Initializes a new instance of the
    /// ReportsIntegrationTests class.
    /// </summary>
    /// <param name="factory">
    /// Custom web application factory.
    /// </param>

    public ReportsIntegrationTests(
        CustomWebApplicationFactory factory)
    {
        _httpClient = factory.CreateClient();
    }

    /// <summary>
    /// Verifies that the dashboard summary
    /// report can be retrieved successfully.
    /// </summary>

    [Fact]
    public async Task GetDashboardSummary_ShouldReturnOk()
    {
        await LoginAsAdmin();

        HttpResponseMessage response =
            await _httpClient.GetAsync(
                "/api/reports/dashboard-summary");

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);
    }

    /// <summary>
    /// Verifies that the car profitability
    /// report can be retrieved successfully.
    /// </summary>

    [Fact]
    public async Task GetCarProfitability_ShouldReturnOk()
    {
        await LoginAsAdmin();

        HttpResponseMessage response =
            await _httpClient.GetAsync(
                "/api/reports/car-profitability");

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);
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

        Assert.Equal(
            HttpStatusCode.OK,
            loginResponse.StatusCode);

        LoginResponseDto? login =
            await loginResponse.Content
                .ReadFromJsonAsync<LoginResponseDto>();

        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(
                "Bearer",
                login!.Token);
    }
}