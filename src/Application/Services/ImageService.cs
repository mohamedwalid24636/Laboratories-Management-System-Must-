using Application.DTOs.Image;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Models;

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
    }
}
