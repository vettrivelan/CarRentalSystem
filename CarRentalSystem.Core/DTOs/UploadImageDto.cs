using Microsoft.AspNetCore.Http;

namespace CarRentalSystem.Core.DTOs
{
    public class UploadImageDto
    {
        public IFormFile File { get; set; }
    }
}