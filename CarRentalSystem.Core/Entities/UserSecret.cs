using CarRentalSystem.Core.Common;
using System.Text.Json.Serialization;

namespace CarRentalSystem.Core.Entities;

public class UserSecret : BaseEntity
{
    public int UserId { get; set; }

    [JsonIgnore]
    public User User { get; set; } = null!;

    [JsonIgnore]
    public string PasswordHash { get; set; } = string.Empty;

    [JsonIgnore]
    public string PasswordSalt { get; set; } = string.Empty;

    [JsonIgnore]
    public int FailedLoginAttempts { get; set; }
}