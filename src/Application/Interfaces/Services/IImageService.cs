using Application.DTOs.Image;
using Domain.Models;

namespace Application.Interfaces.Services
{
    public interface IImageService : IGenericService<Image, int, ImageDto>
    {
    }
}
