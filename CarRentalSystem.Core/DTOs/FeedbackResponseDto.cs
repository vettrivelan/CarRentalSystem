namespace CarRentalSystem.Core.DTOs;

public class FeedbackResponseDto
{
    public int Id { get; set; }

    public int CarId { get; set; }

    public string UserName { get; set; } = string.Empty;

    public int Rating { get; set; }

    public string Comment { get; set; } = string.Empty;
}