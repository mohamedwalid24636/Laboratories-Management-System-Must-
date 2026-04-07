using Application.DTOs.Image;
using Domain.Models;
using Microsoft.AspNetCore.Http;

namespace Application.Interfaces.Services
{
    public interface IImageService : IGenericService<Image, int, ImageDto>
    {
        Task<ImageDto?> UploadImageAsync(IFormFile file, int? labId);
    }
}
