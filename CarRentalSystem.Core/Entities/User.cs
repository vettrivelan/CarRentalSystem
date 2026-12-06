using CarRentalSystem.Core.Common;

namespace CarRentalSystem.Core.Entities;

public class User : BaseEntity
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;

    public DateTime? DateOfBirth { get; set; }

    public string DrivingLicenseNumber { get; set; } = string.Empty;

    public string Role { get; set; } = "Customer";

    public DateTime? LastLogin { get; set; }

    public string AddressLine1 { get; set; } = string.Empty;
    public string AddressLine2 { get; set; } = string.Empty;

    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;

    public string PostalCode { get; set; } = string.Empty;

    public string Country { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    public ICollection<Feedback> Feedbacks { get; set; } = new List<Feedback>();

    public UserSecret? UserSecret { get; set; }

}