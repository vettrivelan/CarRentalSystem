using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using CarRentalSystem.Core.DTOs;
using Xunit;

namespace CarRentalSystem.Tests.Integration;

/// <summary>
/// Integration tests for maintenance endpoints.
/// </summary>

public class MaintenanceIntegrationTests
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _httpClient;

    /// <summary>
    /// Initializes a new instance of the
    /// MaintenanceIntegrationTests class.
    /// </summary>
    /// <param name="factory">
    /// Custom web application factory.
    /// </param>

    public MaintenanceIntegrationTests(
        CustomWebApplicationFactory factory)
    {
        _httpClient = factory.CreateClient();
    }

    /// <summary>
    /// Verifies that an admin can create
    /// a maintenance record successfully.
    /// </summary>

    [Fact]
    public async Task CreateMaintenance_ShouldReturnOk()
    {
        await LoginAsAdmin();

        CreateMaintenanceDto maintenance =
            new()
            {
                CarId = 1,
                Description = "Engine Service",
                Cost = 2500,
                ServiceType = "Regular",
                ServiceProvider = "Toyota Service Center",
                ServiceDate = DateTime.UtcNow,
                NextServiceDate = DateTime.UtcNow.AddMonths(6)
            };

        HttpResponseMessage response =
            await _httpClient.PostAsJsonAsync(
                "/api/maintenance",
                maintenance);

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);
    }

    /// <summary>
    /// Verifies that maintenance records
    /// can be retrieved successfully.
    /// </summary>

    [Fact]
    public async Task GetMaintenances_ShouldReturnOk()
    {
        await LoginAsAdmin();

        HttpResponseMessage response =
            await _httpClient.GetAsync(
                "/api/maintenance");

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);
    }

    /// <summary>
    /// Verifies that a maintenance record
    /// can be retrieved by its identifier.
    /// </summary>

    [Fact]
    public async Task GetMaintenanceById_ShouldReturnOk()
    {
        int maintenanceId =
            await CreateMaintenance();

        HttpResponseMessage response =
            await _httpClient.GetAsync(
                $"/api/maintenance/{maintenanceId}");

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);
    }

    /// <summary>
    /// Verifies that an existing maintenance
    /// record can be updated successfully.
    /// </summary>

    [Fact]
    public async Task UpdateMaintenance_ShouldReturnOk()
    {
        int maintenanceId =
            await CreateMaintenance();

        await LoginAsAdmin();

        UpdateMaintenanceDto maintenance =
            new()
            {
                Description = "Updated Service",
                Cost = 3500,
                ServiceType = "Major",
                ServiceProvider = "Updated Provider",
                ServiceDate = DateTime.UtcNow,
                NextServiceDate = DateTime.UtcNow.AddMonths(12)
            };

        HttpResponseMessage response =
            await _httpClient.PutAsJsonAsync(
                $"/api/maintenance/{maintenanceId}",
                maintenance);

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);
    }

    /// <summary>
    /// Verifies that an existing maintenance
    /// record can be deleted successfully.
    /// </summary>

    [Fact]
    public async Task DeleteMaintenance_ShouldReturnOk()
    {
        int maintenanceId =
            await CreateMaintenance();

        await LoginAsAdmin();

        HttpResponseMessage response =
            await _httpClient.DeleteAsync(
                $"/api/maintenance/{maintenanceId}");

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);
    }

    /// <summary>
    /// Creates a maintenance record and
    /// returns the generated identifier.
    /// </summary>

    private async Task<int> CreateMaintenance()
    {
        await LoginAsAdmin();

        CreateMaintenanceDto maintenance =
            new()
            {
                CarId = 1,
                Description = "Test Maintenance",
                Cost = 2000,
                ServiceType = "Regular",
                ServiceProvider = "Service Center",
                ServiceDate = DateTime.UtcNow,
                NextServiceDate = DateTime.UtcNow.AddMonths(6)
            };

        HttpResponseMessage response =
            await _httpClient.PostAsJsonAsync(
                "/api/maintenance",
                maintenance);

        MaintenanceResponseDto? result =
            await response.Content
                .ReadFromJsonAsync<MaintenanceResponseDto>();

        return result!.Id;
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