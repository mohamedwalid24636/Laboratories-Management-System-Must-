using Domain.Models;
using Shared;

namespace Services.Abstractions
{
    public interface IImageService : IGenericService<Image, int, ImageDto>
    {
    }
}
