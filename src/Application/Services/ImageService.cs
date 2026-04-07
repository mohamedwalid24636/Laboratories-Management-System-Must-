using Application.DTOs.Image;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Models;
using Microsoft.AspNetCore.Http;

namespace Application.Services
{
    public class ImageService : GenericService<Image, int, ImageDto>, IImageService
    {
        public ImageService(IUnitOfWork unitOfWork)
            : base(
                  unitOfWork,
                  dto => new Image
                  {
                      Id = dto.Id,
                      ImgUrl = dto.ImgUrl,
                      LabId = dto.LabId
                  },
                  entity => new ImageDto
                  {
                      Id = entity.Id,
                      ImgUrl = entity.ImgUrl,
                      LabId = entity.LabId
                  }
              )
        {
        }

        public async Task<ImageDto?> UploadImageAsync(IFormFile file, int? labId)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("No file provided.", nameof(file));

            if (labId.HasValue && labId <= 0)
                throw new ArgumentException("Invalid lab ID.", nameof(labId));

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".heic" };
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(extension))
                throw new InvalidOperationException("Invalid file format");

            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var uniqueFileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var relativePath = $"/images/{uniqueFileName}";

            var imageDto = new ImageDto
            {
                ImgUrl = relativePath,
                LabId = labId
            };

            await AddAsync(imageDto);
            return imageDto;
        }
    }
}
