using System.ComponentModel.DataAnnotations;

namespace CarRentalSystem.Core.DTOs;

public class UpdateMaintenanceDto
{
    [Required]
    public string Description { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue,
        ErrorMessage = "Cost must be greater than zero.")]
    public decimal Cost { get; set; }

    public string ServiceType { get; set; } = string.Empty;

    public string ServiceProvider { get; set; } = string.Empty;

    [Required]
    public DateTime? ServiceDate { get; set; }

    public DateTime? NextServiceDate { get; set; }
}