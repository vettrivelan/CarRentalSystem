namespace CarRentalSystem.Core.DTOs;

public class CurrentUserDto
{
    public int UserId { get; set; }

    public string? Email { get; set; }

    public string? Role { get; set; }

    public string? Name { get; set; }
}