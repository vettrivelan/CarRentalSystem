using System.ComponentModel.DataAnnotations;

namespace CarRentalSystem.Core.DTOs;

public class CreateFeedbackDto
{
    [Required]
    public int BookingId { get; set; }

    [Required]
    [Range(1, 5)]
    public int Rating { get; set; }

    [Required]
    [MaxLength(500)]
    public string Comment { get; set; } = string.Empty;
}