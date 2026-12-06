using CarRentalSystem.Core.Entities;

namespace CarRentalSystem.API.Services.Auth;

public interface IJwtService
{
    string GenerateToken(User user);
}