using CarRentalSystem.Core.Interfaces;
using Microsoft.AspNetCore.Http;

namespace CarRentalSystem.API.Services.FileStorage;

public class FileStorageService : IFileStorageService
{
    public async Task<string> UploadImageAsync(
        IFormFile file)
    {
        string uploadsFolder = Path.Combine(
            Directory.GetCurrentDirectory(),
            "wwwroot",
            "uploads");

        if (!Directory.Exists(uploadsFolder))
        {
            Directory.CreateDirectory(
                uploadsFolder);
        }

        string filePath = Path.Combine(
            uploadsFolder,
            file.FileName);

        using FileStream stream =
            new FileStream(
                filePath,
                FileMode.Create);

        await file.CopyToAsync(stream);

        return $"/uploads/{file.FileName}";
    }
}