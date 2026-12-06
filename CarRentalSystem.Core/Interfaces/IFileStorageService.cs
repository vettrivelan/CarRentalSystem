using Microsoft.AspNetCore.Http;

namespace CarRentalSystem.Core.Interfaces;

public interface IFileStorageService
{
    Task<string> UploadImageAsync(
        IFormFile file);
}