namespace CarRentalSystem.Core.DTOs;

public class CarCreatedResponseDto
{
    public int Id { get; set; }

    public string Make { get; set; } = string.Empty;

    public string Model { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;
}